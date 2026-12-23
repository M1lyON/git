"""Iron Duel. Local-only launcher and SQLite save service. Python 3.9+."""
import json, sqlite3, os, webbrowser, sys
from pathlib import Path
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

ROOT = Path(__file__).resolve().parent
DB = ROOT / 'iron_duel.sqlite3'

def connect():
    return sqlite3.connect(DB, timeout=8)

def init():
    with connect() as db:
        db.executescript("""
        CREATE TABLE IF NOT EXISTS events (id TEXT PRIMARY KEY, body TEXT NOT NULL);
        CREATE TABLE IF NOT EXISTS maps (id TEXT PRIMARY KEY, body TEXT NOT NULL);
        """)

class Local(BaseHTTPRequestHandler):
    def log_message(self, *args):
        pass

    def reply(self, data, mime='application/json', status=200):
        if not isinstance(data, bytes):
            data = json.dumps(data, ensure_ascii=False).encode()
        self.send_response(status)
        self.send_header('Content-Type', mime+'; charset=utf-8')
        self.send_header('Content-Length', str(len(data)))
        self.send_header('Cache-Control','no-store')
        self.send_header('X-Content-Type-Options', 'nosniff')
        self.send_header('Cross-Origin-Resource-Policy','same-origin')
        self.end_headers()
        self.wfile.write(data)

    def do_GET(self):
        if self.headers.get('Host') != self.server.host:
            return self.reply({}, status=403)
        if self.path == '/':
            return self.reply((ROOT/'IronDuel.html').read_bytes(),'text/html')
        if self.path == '/data':
            with connect() as db:
                return self.reply({k:[json.loads(row[0]) for row in db.execute(
                    'SELECT body FROM '+k+' ORDER BY rowid')] for k in ['events','maps']})
        self.reply({},status=404)

    def do_POST(self):
        if (self.headers.get('Origin') != 'http://'+self.server.host or
            self.headers.get('Host') != self.server.host or
            self.headers.get_content_type() != 'application/json'):
            return self.reply({},status=403)
        try:
            size=int(self.headers.get('Content-Length','0'))
            if not 0<size<32768:
                raise ValueError()
            body=self.rfile.read(size).decode()
            obj=json.loads(body)
            key=obj['id']
            if not isinstance(key,str) or not 1<=len(key)<=64:
                raise ValueError()
            with connect() as db:
                if self.path=='/event':
                    if len(obj['players'])!=2 or obj['mode'] not in (0,1,2):
                        raise ValueError()
                    db.execute('INSERT OR IGNORE INTO events VALUES(?,?)',(key,body))
                elif self.path=='/map':
                    if len(obj['cells'])!=405 or not all(v in range(5) for v in obj['cells']):
                        raise ValueError()
                    db.execute('INSERT OR REPLACE INTO maps VALUES(?,?)',(key,body))
                elif self.path=='/delete':
                    db.execute('DELETE FROM maps WHERE id=?',(key,))
                else:
                    raise ValueError()
            self.reply({'ok':True})
        except (ValueError,KeyError,TypeError,sqlite3.Error) as exc:
            print('Save error:',exc)
            self.reply({'ok':False},status=400)

if __name__=='__main__':
    init()
    http=ThreadingHTTPServer(('127.0.0.1',0),Local)
    http.host='127.0.0.1:'+str(http.server_port)
    url='http://'+http.host+'/'
    print('Iron Duel  |  '+url,flush=True)
    print('Keep this window open during play. Press Ctrl+C to exit.')
    if '--test' not in sys.argv:
        webbrowser.open(url)
    try:
        http.serve_forever()
    except KeyboardInterrupt:
        pass
    finally:
        http.server_close()
