# Проверенные команды диагностики и тестирования (OpenWrt / BusyBox)

Все команды ниже предназначены исключительно для **безопасной диагностики (read-only)** и проверены на OpenWrt `25.12.6` (BusyBox `ash`). Для второго роутера при необходимости замените `<WAN>` (например, `eth1` или `wan`) и `<LAN>` (`lan2`).

---

## 1. Аппаратура, ОС, память и накопитель

```sh
# Модель, ядро, версия OpenWrt, revision, target
ubus call system board
ubus call system info
tr -d '\0' < /proc/device-tree/model; echo ""
tr '\0' ' ' < /proc/device-tree/compatible; echo ""

# Версия LuCI и установленные пакеты (apk или opkg)
cat /usr/share/ucode/luci/version.uc 2>/dev/null
apk info 2>/dev/null | wc -l || opkg list-installed 2>/dev/null | wc -l

# CPU, инструкции, частота
cat /proc/cpuinfo
ls -la /sys/devices/system/cpu/cpufreq/ 2>/dev/null
grep -iE 'cpu|arm|cci' /sys/kernel/debug/clk/clk_summary 2>/dev/null

# Температурные датчики
for z in /sys/class/thermal/thermal_zone* /sys/class/hwmon/hwmon*; do
  [ -e "$z" ] && echo "--- $z ($(cat $z/type $z/name 2>/dev/null | tr '\n' ' ')) ---"
  cat $z/temp $z/temp*_input 2>/dev/null
done

# Накопитель и реальный вес файлов /overlay
cat /proc/mtd
cat /proc/partitions
df -k
mount
du -sk /overlay/upper 2>/dev/null

# ОЗУ и топ процессов по физической памяти (VmRSS)
free -k
cat /proc/meminfo
for p in /proc/[0-9]*; do
  pid=${p#/proc/}
  rss=$(awk '/^VmRSS:/{print $2}' "$p/status" 2>/dev/null)
  vsz=$(awk '/^VmSize:/{print $2}' "$p/status" 2>/dev/null)
  name=$(awk '/^Name:/{print $2}' "$p/status" 2>/dev/null)
  [ -n "$rss" ] && printf "%7d KB RSS | %7d KB VSZ | %s (pid %s)\n" "$rss" "${vsz:-0}" "$name" "$pid"
done | sort -nr | head -n 20
```

---

## 2. Ethernet, WAN PHY, ошибки и Offloading

```sh
# Состояние и драйвер порта (<WAN> заменить на имя интерфейса, напр. eth1)
/usr/sbin/ethtool eth1
/usr/sbin/ethtool -i eth1
/usr/sbin/ethtool --show-eee eth1
/usr/sbin/ethtool -S eth1 | grep -iE 'err|drop|fcs|crc|long|short|align|jabber|rx_|tx_' | grep -v ': 0$'

# Счётчики ядра по всем интерфейсам
for iface in eth0 eth1 lan1 lan2 lan3 lan4 lan5 br-lan pppoe-wan; do
  [ -e "/sys/class/net/$iface" ] || continue
  echo "--- $iface (speed=$(cat /sys/class/net/$iface/speed 2>/dev/null)) ---"
  ip -s -s link show dev "$iface"
done

# Firewall, Flow Offloading и модули ядра
uci show firewall | grep -iE 'defaults|offload|synflood|input|output|forward|masq'
lsmod | grep -iE 'ppe|wed|offload|crypto|safexcel|nf_flow'
```

---

## 3. Wi-Fi (диапазоны, каналы и клиенты)

```sh
iwinfo
for d in $(iw dev | awk '/Interface/{print $2}'); do
  echo "=== $d ==="
  iw dev "$d" info
  iw dev "$d" station dump
  iw dev "$d" survey dump
done
iw list | grep -E 'Wiphy|Band |MHz \[|HT |VHT|HE '
```

---

## 4. Локальные тесты CPU и памяти (без зависимости от сети)

```sh
t_now() { awk '{print $1}' /proc/uptime; }
t_diff() { awk -v a="$1" -v b="$2" 'BEGIN{printf "%.2f", b-a}'; }
rate() { awk -v mb="$1" -v dt="$2" 'BEGIN{printf "%.1f", mb/dt}'; }

t1=$(t_now); dd if=/dev/zero bs=1M count=256 2>/dev/null | sha256sum >/dev/null; t2=$(t_now)
dt=$(t_diff "$t1" "$t2"); echo "SHA256_1T: ${dt}s | $(rate 256 $dt) MB/s"

t1=$(t_now)
dd if=/dev/zero bs=1M count=256 2>/dev/null | sha256sum >/dev/null &
dd if=/dev/zero bs=1M count=256 2>/dev/null | sha256sum >/dev/null &
dd if=/dev/zero bs=1M count=256 2>/dev/null | sha256sum >/dev/null &
dd if=/dev/zero bs=1M count=256 2>/dev/null | sha256sum >/dev/null &
wait; t2=$(t_now)
dt=$(t_diff "$t1" "$t2"); echo "SHA256_4T: ${dt}s | $(rate 1024 $dt) MB/s"

t1=$(t_now); dd if=/dev/zero bs=1M count=512 2>/dev/null | md5sum >/dev/null; t2=$(t_now)
dt=$(t_diff "$t1" "$t2"); echo "MD5_1T: ${dt}s | $(rate 512 $dt) MB/s"

t1=$(t_now); dd if=/dev/zero bs=1M count=512 2>/dev/null | gzip -1 >/dev/null; t2=$(t_now)
dt=$(t_diff "$t1" "$t2"); echo "GZIP1_1T: ${dt}s | $(rate 512 $dt) MB/s"

t1=$(t_now); awk 'BEGIN{s=0; for(i=1;i<=3000000;i++) s+=i*0.5; print s}' >/dev/null; t2=$(t_now)
echo "AWK_3M: $(t_diff "$t1" "$t2")s"

t1=$(t_now); dd if=/dev/zero of=/dev/null bs=1M count=4096 2>/dev/null; t2=$(t_now)
dt=$(t_diff "$t1" "$t2"); echo "MEM_4GB: ${dt}s | $(rate 4096 $dt) MB/s"
```

---

## 5. По-ядерная нагрузка CPU, скорость WAN и Ping/Jitter

```sh
# Замер CPU по каждому ядру и трафика WAN за N=4 секунд (применим и в простое, и во время нагрузки на ПК)
SEC=4; WAN=eth1; CORES=$(grep -c '^processor' /proc/cpuinfo)
TPID=$(pidof tachyon-core)
s1=$(grep '^cpu' /proc/stat)
p1=$(awk '{print $14+$15}' /proc/$TPID/stat 2>/dev/null)
n1=$(awk -v w="${WAN}:" '$1==w{print $2, $10}' /proc/net/dev)
sleep "$SEC"
s2=$(grep '^cpu' /proc/stat)
p2=$(awk '{print $14+$15}' /proc/$TPID/stat 2>/dev/null)
n2=$(awk -v w="${WAN}:" '$1==w{print $2, $10}' /proc/net/dev)
awk -v s1="$s1" -v s2="$s2" -v p1="$p1" -v p2="$p2" -v n1="$n1" -v n2="$n2" -v sec="$SEC" -v nc="$CORES" 'BEGIN{
  split(s1,a,"\n"); split(s2,b,"\n");
  for(i=1;i<=length(a);i++){
    split(a[i],f1,/[ ]+/); split(b[i],f2,/[ ]+/);
    b1=f1[2]+f1[3]+f1[4]+f1[6]+f1[7]+f1[8]; t1=b1+f1[5];
    b2=f2[2]+f2[3]+f2[4]+f2[6]+f2[7]+f2[8]; t2=b2+f2[5];
    dt=t2-t1; db=b2-b1; printf "%s=%.1f%% ", f1[1], (dt>0?db*100/dt:0);
    if(f1[1]=="cpu") dt_all=dt;
  }
  split(n1,x1," "); split(n2,x2," "); dp=p2-p1;
  printf "| TACHYON=%.1f%%_all (%.1f%%_1c) | WAN_RX=%.1f WAN_TX=%.1f Mbps\n",
    (dt_all>0?dp*100/dt_all:0), (dt_all>0?dp*100*nc/dt_all:0),
    (x2[1]-x1[1])*8/1000000/sec, (x2[2]-x1[2])*8/1000000/sec
}'

# Ping и Jitter (avg |ΔRTT|) на 20 пакетах
for h in 77.88.8.8 1.1.1.1; do
  raw=$(ping -c 20 -W 1 "$h")
  echo "$raw" | tail -n 3
  echo "$raw" | awk -F'time=' '/time=/{split($2,a," "); t=a[1]+0; n++; if(n>1){d=t-p; if(d<0)d=-d; js+=d}; p=t} END{if(n>1) printf "JITTER=%.3f ms\n", js/(n-1)}'
done
```

---

## 6. Проверка стабильности и логов

```sh
dmesg | grep -iE 'warn|err|fail|oom|drop|downshift|crc|overrun|throttle|thermal|wifi|pppoe' | tail -n 50
logread | grep -iE 'err|warn|fail|oom|killed|segfault|crash|restart|PADO|Downshift' | tail -n 50
```
