# История изменений и диагностических этапов (Flint 2)

Хронология зафиксированных событий в текущем цикле настройки и обследования экземпляра **GL.iNet Flint 2 (`GL-MT6000`)**.

---

## 2026-11-30

1. **Первоначальная настройка маршрутизации и VPN (`tachyon 2.0.0-rc.6`, `tachyon-core 0.6.9`):**
   - Подтверждён чистый OpenWrt `25.12.6 r33311-981c978eff`.
   - Активированы и проверены режим `selective_tproxy`, DoH с detour, защита от утечек (`block_doh`, `dns_intercept_all`, `webrtc_leak_protect`, `disable_quic`, `ipv6_leak_guard`), секции `AdBlock_Tachyon`, `Direct_Games_RU`, `BypassZona`, `BypassTorrents`, `Direct_Games_DNS`, `main`.
2. **Полное отключение IPv6 на роутере и в `tachyon`:**
   - Выполнено через штатные настройки `uci` (`network.wan.ipv6='0'`, `network.wan6.disabled='1'`, `network.lan.ip6assign='0'`, `network.lan.delegate='0'`, отключены DHCPv6/RA) и параметры `tachyon` (`enable_ipv6: false`).
3. **Первичная диагностика дискового пространства, ОЗУ и скорости (17:53–18:18):**
   - Установлено, что `~220.6 MiB` занятости `/overlay` по `df` складываются из `~28.5–31.1 MiB` реальных файлов `/overlay/upper` и ~`192 MiB` служебной разметки ФС `F2FS` на `7.23 GiB`.
   - В `dmesg` выявлено ограничение скорости на WAN-порту `eth1`: периодические срабатывания `Downshift occurred from negotiated speed 1Gbps to actual speed 100Mbps` и ошибки `rx_crc_errors`.
   - После физического переподключения кабеля в `eth1` (через проверку соседнего порта `lan1`) зафиксировано кратковременное восстановление `1Gbps/Full`, а спустя ~7 минут — повторный самопроизвольный `Link is Down` и возврат в `100Mbps/Full`.

## 2026-12-01 (01:35–01:52)

4. **Полный эталонный бенчмарк в режиме чистого чтения (`eth1` в состоянии `1000Mb/s Full`):**
   - Проведены и зафиксированы локальные тесты CPU и памяти (`SHA-256` 1/4 потока, `MD5`, `GZIP -1`, `AWK`, `dd`).
   - Проведена серия 3-кратных сетевых тестов Direct (Download с ПК и роутера, Upload с роутера) и VPN (Download и Upload с ПК через `VLESS`) с по-ядерным контролем `/proc/stat`, `tachyon-core`, температуры и счётчиков `eth1`.
   - Снята полная диагностика портов `eth1`, `eth0`, `lan1`, `lan2` через `/usr/sbin/ethtool` (`ethtool`, `ethtool -i`, `ethtool --show-eee`, `ethtool -S`).
   - Подготовлена и опубликована структурированная техническая база в каталоге `flint-2/` для последующего 1-в-1 сравнения с **Cudy WR3000P v1**.
