# Tải số liệu bản đồ thật cho sa bàn về Temp/gis (độ cao, độ sâu, đường viền rạn và đảo). Đã có file thì bỏ qua.
#   python Tools/lay-ban-do.py      rồi chạy Tools/dung-sa-ban.py
# Nguồn: OpenStreetMap (giấy phép ODbL) qua Overpass; ô độ cao Terrain Tiles (Mapzen: SRTM, GMTED2010, ETOPO1).
import concurrent.futures as cf, json, math, os, time, urllib.parse, urllib.request
RA = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../Temp/gis/'); os.makedirs(RA, exist_ok=True)
def tai(u, d=None): return urllib.request.urlopen(urllib.request.Request(u, data=d, headers={'User-Agent': 'map-geometry-script/1.0', 'Accept': '*/*'}), timeout=60).read()
def osm(ten, o):
    f = RA + ten + '.json'
    if os.path.exists(f): return
    q = f'[out:json][timeout:60];(nwr["natural"="reef"]({o});nwr["natural"="coastline"]({o});nwr["place"~"island|islet|archipelago"]({o});nwr["natural"~"shoal|sand"]({o}););out geom;'
    for i in range(4):
        try: b = tai('https://overpass-api.de/api/interpreter', urllib.parse.urlencode({'data': q}).encode()); json.loads(b); open(f, 'wb').write(b); return
        except Exception as e: print(ten, 'thử lại:', str(e)[:80]); time.sleep(5)
    raise SystemExit(f'Không tải được {ten}, chạy lại sau.')
def o_do_cao(x, y):
    f = RA + f't_7_{x}_{y}.png'
    if not os.path.exists(f): open(f, 'wb').write(tai(f'https://s3.amazonaws.com/elevation-tiles-prod/terrarium/7/{x}/{y}.png'))
osm('hs', '15.6,111.0,17.3,113.0'); osm('ts', '7.3,111.4,11.7,115.0')   # lần lượt: máy chủ công cộng, không gọi dồn
with cf.ThreadPoolExecutor(6) as ex: list(ex.map(lambda t: o_do_cao(*t), [(x, y) for x in range(100, 106) for y in range(57, 62)]))
print('Đủ số liệu trong Temp/gis')
