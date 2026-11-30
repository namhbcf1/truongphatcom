# Сетевая архитектура: WAN, LAN, PPPoE, DNS и IPv6

Все параметры в этом файле получены непосредственно через `uci show`, `/etc/board.json`, `ip -s -s link`, `ethtool` и `netstat` и очищены от персональных данных.

---

## 1. Общая логическая схема сети

```text
[Провайдер, тариф 300 Мбит/с]
          │  Ethernet (PPPoE)
          ▼
[eth1 · RTL8221B-VB-CG 2.5G PHY] ──► [pppoe-wan (MTU 1492, IPv4, IPv6=off)]
                                                    │
                                       fw4 NAT + nftables TachyonTable (:1602)
                                                    │
                                    ┌───────────────┴───────────────┐
                                    ▼                               ▼
                         [Прямой выход (Direct)]         [tachyon-core (VLESS)]
                                    └───────────────┬───────────────┘
                                                    │
                                            [eth0 (2500 Full)]
                                                    ▼
                                     [Внутренний свитч MT7531]
                                                    │
                                        [Мост br-lan (192.168.1.1/24)]
                                         ├── lan1..lan5 (ПК на lan2 @ 1000 Full)
                                         └── Wi-Fi phy0-ap0 (2.4G) + phy1-ap0 (5G)
```

---

## 2. Конфигурация WAN, LAN и PPPoE

| Параметр UCI / интерфейса | Значение | Примечание |
| :--- | :--- | :--- |
| **`network.wan.device`** | `'eth1'` | Физический WAN-порт `2.5G` |
| **`network.wan.proto`** | `'pppoe'` | Аутентификация PPPoE (`[REDACTED]`), `mtu=1492` на `pppoe-wan` |
| **`network.wan.ipv6`** | `'0'` | IPv6 на WAN отключён (для исключения утечек и проблем маршрутизации) |
| **`network.wan6.disabled`** | `'1'` | Интерфейс `wan6` (`dhcpv6`) отключён |
| **`network.lan.device`** | `'br-lan'` | Мост включает порты `'lan1' 'lan2' 'lan3' 'lan4' 'lan5'` и Wi-Fi `phy0-ap0`, `phy1-ap0` |
| **`network.lan.ipaddr`** | `'192.168.1.1/24'` | Стандартная подсеть OpenWrt LAN |
| **`network.lan.ip6assign` / `delegate`** | `'0'` / `'0'` | Делегирование и раздача IPv6 в LAN отключены |
| **`network.globals.packet_steering`** | `'1'` | Распределение обработки пакетов между ядрами CPU включено |

*(Настройки DHCPv6/RA со стороны `dhcp.lan` дополнительно отключены, что подтверждается проверкой №16 в `tachyon status`: «IPv6 неактивен: проверка odhcpd IPv6 DNS пропущена».)*

---

## 3. Таблица всех Ethernet и сетевых интерфейсов (до и после серии тестов)

За время нагрузочной серии тестов (`task-958`, 3 прогона Direct + VPN Download/Upload) через `eth1` прошло более `1.1 ГБ` входящего и `>310 МБ` исходящего трафика.

| Интерфейс | Состояние (`operstate`) | Скорость / Duplex | Автосогласование (`ethtool`) | MTU | RX / TX до → после (байты) | Ошибки / CRC / Dropped |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **`eth0`** | `up` (`carrier=1`) | `2500 Mb/s` / `Full` | `on` (партнёр: `No`, фикс. `2500baseT/Full`) | `1504` | RX `14.88 GB → 15.06 GB`<br>TX `50.36 GB → 51.49 GB` | `errors=0`, `crc=0`, `rx_dropped=2838` (`+0` в тесте) |
| **`eth1`** | `up` (`carrier=1`) | `1000 Mb/s` / `Full` *(ранее падал в `100`)* | `on` | `1500` | RX `66.80 GB → 67.93 GB`<br>TX `16.25 GB → 16.56 GB` | `rx_errors=2`, `rx_length=19`, **`rx_crc=233`** (`+0` в тесте), `rx_dropped=76990→77281`, `tx_dropped=25` |
| **`lan1`** | `down` (`carrier=0`) | `Unknown` (`Link detected: no`) | `on` (`10..2500 Full`) | `1500` | RX `18 056 B` / TX `46 B` | `errors=0`, `crc=0`, `dropped=0` |
| **`lan2`** | `up` (`carrier=1`) | **`1000 Mb/s` / `Full`** | `on` | `1500` | RX `14.78 GB → 14.96 GB`<br>TX `49.10 GB → 50.19 GB` | `errors=0`, `crc=0`, `dropped=0` |
| **`lan3–lan5`** | `lowerlayerdown` | `-1` | Не подключены | `1500` | `0 B` | `0` |
| **`br-lan`** | `up` (`carrier=1`) | `1000` (агрегат) | — | `1500` | RX `15.23 GB → 15.40 GB`<br>TX `65.41 GB → 66.50 GB` | `errors=0`, `rx_dropped=108` (`+0`), `tx_dropped=3` (`+0`) |
| **`pppoe-wan`** | `unknown` (`LOWER_UP`) | — | — | `1492` | RX `19.28 GB → 20.37 GB`<br>TX `2.62 GB → 2.92 GB` | `errors=0`, `crc=0`, `rx_dropped=584` (`+0`), `tx_dropped=0` |

> **Замечание по `rx_dropped` на `eth1`:** счётчик `rx_dropped` на `eth1` растёт примерно на ~2 пакета/с даже в простое (`76 990 → 77 281` за тест) — это штатное отбрасывание не-PPPoE L2-кадров (ARP/широковещательных/IPv6-рассылок в сегменте провайдера), так как на самом `eth1` нет IPv4-адреса, а реальный трафик идёт внутри `pppoe-wan` (где `rx_dropped=584` и не рос во время тестов). В отличие от `rx_dropped`, **`rx_crc_errors` (`rx_fcs_errors = 233`) и `rx_length_errors` (`rx_long_errors = 19`) являются аппаратными физическими ошибками кабеля/линии**.

---

## 4. DNS-каскад и открытые порты на роутере

- **Каскад DNS (подтверждён через `netstat -lntup` и `tachyon status`):**
  1. `dnsmasq` слушает `:53` на `127.0.0.1` и `192.168.1.1` (`noresolv=1`) и перенаправляет запросы на `127.0.0.42:53` (`tachyon-core` `dns-in`).
  2. `tachyon-core` использует `FakeIP` (`198.18.0.0/15`, на момент проверки `392/32768` записей, вытеснений `0`), локальные домены (`.lan`, `.local`, `home.arpa`) возвращает обратно в `dnsmasq`, внешние — резолвит через DoH (с маршрутизацией через секцию `main` при включённом `dns_detour_enabled`).
- **Основные слушающие порты (`netstat`):**
  - `22` (`dropbear` SSH)
  - `80`, `443` (`uhttpd` LuCI)
  - `1602` (`tachyon-core` TProxy TCP/UDP)
  - `1680` (`tachyon` web UI / daemon)
  - `9090` (`tachyon-core` Clash API с авторизацией по секрету)
  - `127.0.0.1:4534`, `127.0.0.1:4536` (`tachyon-core` mixed-inbounds)
