# Прошивка, ядро, драйверы и системные службы

Все сведения в этом документе подтверждены напрямую командами на устройстве.

---

## 1. Версия прошивки и базовой ОС

| Компонент | Значение | Источник проверки |
| :--- | :--- | :--- |
| **Дистрибутив** | Чистый **OpenWrt `25.12.6`** (не стоковая прошивка GL.iNet) | `ubus call system board`, `/etc/openwrt_release` |
| **Revision** | `r33311-981c978eff` | `ubus call system board` |
| **Target** | `mediatek/filogic` | `ubus call system board` |
| **Архитектура пакетов** | `aarch64_cortex-a53` | `/etc/openwrt_release` |
| **Ядро Linux** | **`6.12.112`** | `ubus call system board`, `ethtool -i` |
| **Корневая ФС** | `squashfs` + `overlay` на `F2FS` | `ubus call system board`, `mount` |
| **Веб-интерфейс LuCI** | **`26.288.56989~75a306d`** (`LuCI HEAD detached at 75a306df`) | `/usr/share/ucode/luci/version.uc`, `apk info -v` |
| **Загрузчик / параметры ядра** | `root=PARTLABEL=rootfs rootwait`; U-Boot с `u-boot-env-layout` на `mmcblk0`; точная версия U-Boot **НЕ ПРОВЕРЕНА** (`Invalid calculated CRC32` при чтении `u-boot-env`) | `/proc/cmdline`, `dmesg` |

---

## 2. Пакетный менеджер и ключевые пакеты

В OpenWrt `25.12.6` используется новый пакетный менеджер **`apk`** (утилита `opkg` в прошивке отсутствует).

- **Всего установлено пакетов (`apk info | wc -l`):** **`197`**
- **Наличие `Podkop`:** отсутствует (`none`)
- **Установленный VPN / DPI-комплекс:** `tachyon-2.0.0_rc6-r1` (`tachyon 2.0.0-rc.6`), `tachyon-core-0.6.9-r1`

Ключевые сетевые, системные и Wi-Fi пакеты (выборка из `apk info -v`):
- **Ядро и сеть:** `nftables-json-1.1.6-r2`, `ethtool-6.15-r1`, `dnsmasq-2.93-r1`, `ppp-2.5.2-r4`, `ppp-mod-pppoe-2.5.2-r4`
- **Драйверы Wi-Fi:** `kmod-mt76-connac`, `kmod-mt76-core`, `kmod-mt7915e`, `kmod-mt7986-firmware` (`6.12.112.2026.03.19~39c960c3-r3`), `hostapd-common`, `wpad-basic-mbedtls` (`2025.08.26~ca266cc2-r6`)
- **Netfilter / Offload / TProxy:** `kmod-nf-conntrack`, `kmod-nf-conntrack6`, `kmod-nf-flow`, `kmod-nf-nat`, `kmod-nf-tproxy`, `kmod-nft-core`, `kmod-nft-fib`, `kmod-nft-nat`, `kmod-nft-offload`, `kmod-nft-tproxy`
- **LuCI:** `luci-26.288.56989~75a306d`, `luci-light`, `luci-ssl`, `luci-mod-admin-full`, `luci-app-firewall`, `luci-app-package-manager`, `luci-app-attendedsysupgrade`, `luci-app-ttyd`

---

## 3. Драйверы сетевых интерфейсов и модули ядра

По данным `ethtool -i`, `iwinfo` и `lsmod`:

| Подсистема | Драйвер / Модуль | Версия / Адрес |
| :--- | :--- | :--- |
| **Ethernet MAC (`eth0`, `eth1`)** | `mtk_soc_eth` | `6.12.112`, `bus-info: 15100000.ethernet` |
| **Внешний PHY `eth1`** | `RTL8221B-VB-CG 2.5Gbps PHY (C45)` | `mdio-bus:01` (`irq=61`), режим `sgmii` / `2500base-x` |
| **Порты свитча `lan1..lan5`** | `dsa` + `mt7530-mdio` | `6.12.112`, `bus-info: platform`, `mdio-bus:1f` |
| **Wi-Fi 2.4 & 5 GHz** | `mt798x-wmac` / `mt7915e` (`mac80211` / `nl80211`) | `18000000.wifi`, firmware `20240823` |
| **Криптодвижок** | `crypto_safexcel` (`authenc`, `sha1_generic`, `libdes`, `md5`) | `refcnt=0` (загружен) |
| **Межсетевой экран и NAT** | `nf_tables`, `nf_conntrack`, `nft_tproxy`, `nft_nat`, `nft_masq` | Активно используется `TachyonTable` (`TProxy`) и `fw4` |

---

## 4. Запущенные службы и состояние Firewall / Flow Offloading

### Активные службы (`/etc/init.d/* running`)
`dnsmasq`, `dropbear` (SSH), `log` (`logd`), `network` (`netifd`), `odhcpd`, `rpcd`, `sysntpd` (`ntpd`), `tachyon` (+ `tachyon-core`), `ttyd`, `uhttpd` (LuCI HTTP/HTTPS), `urngd`, `wpad` (`hostapd` + `wpa_supplicant`).

### Состояние Firewall (`uci show firewall`)
- **Политики по умолчанию (`firewall.@defaults[0]`):** `syn_flood='1'`, `input='REJECT'`, `output='ACCEPT'`, `forward='REJECT'`.
- **Зона `lan` (`zone[0]`):** `input='ACCEPT'`, `output='ACCEPT'`, `forward='ACCEPT'`.
- **Зона `wan` (`zone[1]`):** `input='REJECT'`, `output='ACCEPT'`, `forward='DROP'`, `masq='1'` (NAT включён).
- **Разрешён форвардинг:** `lan -> wan`.

### Hardware и Software Flow Offloading
- **Software Flow Offloading:** **ОТКЛЮЧЁН** (`flow_offloading` не задан в `firewall.@defaults[0]`).
- **Hardware Flow Offloading:** **ОТКЛЮЧЁН** (`flow_offloading_hw` не задан; модуль ядра `mtk_ppe` отсутствует; загруженный `nft_flow_offload` имеет `refcnt=0`).
- **Причина (подтверждена через `tachyon status`, проверка №15):** `tachyon` требует выключенного Flow Offloading во избежание конфликта с правилами `nftables` `TProxy` на порту `:1602` (`"Конфликтов с netfilter/TProxy не обнаружено"`).
