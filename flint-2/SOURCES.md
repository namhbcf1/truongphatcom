# Официальные источники и локальные основания данных

Все внешние URL проверены на доступность (`HTTP 200 OK`) на момент составления документации.

---

## 1. Официальная документация и ресурсы

1. **OpenWrt — страница устройства GL.iNet GL-MT6000 (Flint 2):**
   https://openwrt.org/toh/gl.inet/gl-mt6000
2. **OpenWrt — страница устройства Cudy WR3000P v1:**
   https://openwrt.org/toh/cudy/wr3000p_v1
3. **OpenWrt Releases — таргет `mediatek/filogic` (ветка `25.12.6`):**
   https://downloads.openwrt.org/releases/25.12.6/targets/mediatek/filogic/
4. **OpenWrt Docs — конфигурация Firewall и Flow Offloading:**
   https://openwrt.org/docs/guide-user/firewall/firewall_configuration
5. **OpenWrt Docs — базовая документация по Wi-Fi:**
   https://openwrt.org/docs/guide-user/network/wifi/basic
6. **GL.iNet — официальная страница продукта Flint 2 (GL-MT6000):**
   https://www.gl-inet.com/products/gl-mt6000/
7. **GL.iNet Docs — руководство пользователя GL-MT6000:**
   https://docs.gl-inet.com/router/en/4/user_guide/gl-mt6000/
8. **MediaTek — платформа Filogic 830 (`MT7986A`):**
   https://www.mediatek.com/products/broadband-wifi/mediatek-filogic-830
9. **Cudy — официальная страница продукта WR3000P v1:**
   https://www.cudy.com/products/wr3000p-1-0

---

## 2. Локальные источники (непосредственные замеры на устройстве)

- Вывод штатных интерфейсов ядра Linux (`6.12.112`): `/proc/cpuinfo`, `/proc/meminfo`, `/proc/stat`, `/proc/net/dev`, `/proc/uptime`, `/proc/partitions`, `/proc/mtd`, `/proc/cmdline`, `/proc/device-tree/*`, `/sys/class/net/*`, `/sys/class/thermal/*`, `/sys/class/hwmon/*`, `/sys/kernel/debug/clk/clk_summary`.
- Диагностика OpenWrt и драйверов: `ubus call system board`, `ubus call system info`, `uci show`, `apk info -v`, `lsmod`, `df -k`, `du -sk`, `mount`, `ip -s -s link`, `dmesg`, `logread`.
- Сетевая и беспроводная диагностика: `/usr/sbin/ethtool` (`eth1`, `eth0`, `lan1`, `lan2`), `iwinfo`, `iw list`, `iw dev ... info / station dump`, `/etc/board.json`, `tachyon status`, Clash API (`127.0.0.1:9090/connections`).
- Результаты замеров сохранены в процессе обследования на самом роутере в `/tmp/flint2_benchmark.md` и `/tmp/flint2_raw_results.txt` (временная ОЗУ-папка роутера до перезагрузки).
