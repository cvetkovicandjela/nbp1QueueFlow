# Pokretanje

1. Pokrenite Docker Desktop, pa u folderu projekta: `docker compose up -d`
2. `dotnet run`
3. Swagger: http://localhost:5000
4. RedisInsight (pregled podataka u bazi): http://localhost:8001

Admin nalog (kreira se automatski): `admin@queueflow.com` / `admin123`

## Redis strukture

| Kljuc | Struktura | Namena |
|---|---|---|
| `user:{id}` | Hash | podaci o korisniku |
| `user:email:{email}` | String | pretraga korisnika po email-u |
| `session:{token}` | String (TTL 8h) | prijavljeni korisnik |
| `service:{id}` | Hash | podaci o usluzi |
| `services` | Set | ID-jevi svih usluga |
| `ticket:{id}` | Hash | podaci o tiketu |
| `queue:{serviceId}` | Sorted Set | red cekanja usluge (score = redosled) |
| `user:{id}:tickets` | Sorted Set | istorija tiketa korisnika |
| `tickets:history` | Sorted Set | zavrseni / otkazani / preskoceni tiketi |
| `queue:updates` | Pub/Sub | obavestenja o promeni reda |
| `next:*:id` | String (brojac) | generisanje ID-jeva |

Score tiketa: `broj_tiketa - prioritet * 1 000 000` (manji score = ranije na redu).