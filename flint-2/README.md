# GL.iNet Flint 2 (GL-MT6000) — Техническая база и эталон для сравнения

Этот каталог содержит подробную техническую документацию по экземпляру роутера **GL.iNet Flint 2 (`GL-MT6000`)** под управлением чистого **OpenWrt `25.12.6`** (`r33311-981c978eff`), собранную в режиме чистого чтения и подготовленную для объективного сопоставления с **Cudy WR3000P v1** (`OpenWrt 25.12.5`, `r33051`, `LuCI 26.218`).

> **Конфиденциальность:** все учётные данные, внешние IP-адреса, MAC-адреса, SSID Wi-Fi, адреса и ключи VPN-подписок, а также локальные пути пользователя удалены или заменены безопасными маркерами (`[REDACTED]`, `192.0.2.x`, `[VPN_OUTBOUND]`).

---

## Легенда статусов достоверности

- **ПОДТВЕРЖДЕНО** — значение получено непосредственно на работающем роутере штатными командами OpenWrt/Linux или серией воспроизводимых замеров.
- **ПАСПОРТНЫЕ ДАННЫЕ (НЕ ПРОВЕРЕНО)** — взято из официальной спецификации производителя / OpenWrt Wiki и не проверялось инструментально на данном экземпляре.
- **НЕТ ИЗМЕРЕНИЙ** — практический тест не проводился (причины и методика замера описаны отдельно).

---

## Быстрое резюме экземпляра (по замерам от 2026-11-30 — 2026-12-01)

| Параметр | Фактическое значение (Flint 2) | Источник проверки |
| :--- | :--- | :--- |
| **Модель / SoC** | `GL.iNet GL-MT6000` / `MediaTek MT7986A` (`Filogic 830`) | `/proc/device-tree/compatible`, `ubus call system board` |
| **CPU** | 4 ядра `ARMv8` (`aarch64_cortex-a53`), фикс. `2000 МГц` | `/proc/cpuinfo`, `/sys/kernel/debug/clk/clk_summary` |
| **RAM** | `986.36 MiB` (`1 010 032 KiB`), доступно `797.5–798.8 MiB` (~`81%`) | `/proc/meminfo`, `free -k` |
| **Flash / ФС** | eMMC `8GTF4R` (`7.28 GiB`, HS400), `/overlay` `7.23 GiB` (`F2FS`), свободно `7.01 GiB` | `dmesg`, `df -k`, `mount`, `du -sk /overlay/upper` |
| **ОС / Ядро / UI** | OpenWrt `25.12.6` (`r33311-981c978eff`), Linux `6.12.112`, LuCI `26.288.56989~75a306d` | `ubus call system board`, `version.uc` |
| **WAN / LAN** | `eth1` (`2.5G` PHY `RTL8221B-VB-CG`, текущий линк `1000 Full`) + `eth0` (`2500`) + `lan1..lan5` | `ethtool`, `ip -s -s link`, `/sys/class/net/*` |
| **Wi-Fi** | Dual-band `802.11ax` (`Wi-Fi 6`, `4x4 MIMO` 2.4 и 5 ГГц, до `HE160` на 5 ГГц) | `iw list`, `iwinfo`, `/etc/board.json` |
| **Скорость (тариф 300 Мбит/с)** | Direct DL ср. `290.9 Мбит/с` (CPU `15.8%`); VPN DL ср. `309.9 Мбит/с` (CPU `15.8%`) | 3-кратные замеры `curl.exe` + `/proc/stat` + `eth1` |
| **Выявленная проблема** | Нестабильность WAN `eth1`: `8` событий `Downshift 1Gbps → 100Mbps`, `rx_fcs_errors: 233` | `dmesg`, `ethtool -S eth1`, `logread` |

---

## Навигация по документации

| Файл | Назначение |
| :--- | :--- |
| [`HARDWARE.md`](HARDWARE.md) | SoC, ядра CPU, частоты, криптоинструкции, RAM, eMMC-накопитель, датчики температуры, питание |
| [`FIRMWARE.md`](FIRMWARE.md) | Прошивка OpenWrt, ядро, загрузчик, `apk`-пакеты, службы, Firewall, Flow Offloading |
| [`NETWORK.md`](NETWORK.md) | Сетевая архитектура (WAN, LAN, PPPoE, DSA-свитч, IPv6, DNS), таблица всех портов |
| [`WAN_PHY.md`](WAN_PHY.md) | Подробное расследование интерфейса `eth1` и PHY `RTL8221B-VB-CG` (`Downshift`, `ethtool`, `EEE`) |
| [`WIFI.md`](WIFI.md) | Характеристики радиомодулей `2.4 GHz` и `5 GHz`, каналы, MIMO, клиенты, ограничения |
| [`VPN.md`](VPN.md) | Служба `tachyon` / `tachyon-core`, режим `selective_tproxy`, `FakeIP`, DoH и защита от утечек |
| [`PERFORMANCE.md`](PERFORMANCE.md) | Все измеренные результаты CPU, памяти, Direct/VPN Download & Upload, Ping и Jitter |
| [`DIAGNOSTICS.md`](DIAGNOSTICS.md) | Системная стабильность, журнал ошибок ядра и служб, статус `tachyon`, недоступные тесты |
| [`COMPARISON.md`](COMPARISON.md) | Сравнительная таблица **Flint 2** vs **Cudy WR3000P v1** (без вымышленных результатов) |
| [`COMPARISON_MISSING_DATA.md`](COMPARISON_MISSING_DATA.md) | Подробный перечень недостающих данных для объективного сравнения двух роутеров |
| [`TEST_METHODS.md`](TEST_METHODS.md) | Единая строгая методика тестирования 1-в-1 для обоих роутеров |
| [`TEST_COMMANDS.md`](TEST_COMMANDS.md) | Готовые проверенные read-only команды OpenWrt / BusyBox / `ethtool` / `iw` |
| [`CHANGELOG.md`](CHANGELOG.md) | Хронология изменений конфигурации и этапов диагностики в текущем цикле |
| [`SOURCES.md`](SOURCES.md) | Проверенные официальные источники (GL.iNet, OpenWrt Wiki, MediaTek, Cudy) |
