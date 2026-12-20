// Invite lookup for SPTpp Launcher 1.1.0+ (decision 27T). A Cloudflare Worker with one KV namespace bound as INVITES.
//
// POST {"code": "RustyOtter#4821"}  ->  200 {"main": "host:port", "fallback": "host:port"}
//                                        404 {"error": "not found"} for unknown, expired, used-up or rate-limited codes.
//
// The host's machine fills the KV namespace. It holds only:
//   cfg:salt          a random salt
//   i:<sha256(salt + normalized code)>  -> {"main", "fallback", "expires"}   (written with a KV expiration)
// No codes in plain text and no keys. The server address is all this hands out; the code itself is checked again by
// the game server, which then issues the friend's personal key.

const LIMIT = 10;            // lookups per address
const WINDOW = 600;          // seconds

const reply = (status, body) =>
  new Response(JSON.stringify(body), { status, headers: { "content-type": "application/json", "cache-control": "no-store" } });
const notFound = () => reply(404, { error: "not found" });

async function sha256(text) {
  const bytes = await crypto.subtle.digest("SHA-256", new TextEncoder().encode(text));
  return [...new Uint8Array(bytes)].map((b) => b.toString(16).padStart(2, "0")).join("");
}

export default {
  async fetch(request, env) {
    if (request.method !== "POST") return notFound();
    const salt = await env.INVITES.get("cfg:salt");
    if (!salt) return notFound();

    // Rate limit per address (KV is eventually consistent, so this is a soft cap; the game server locks hard).
    const ip = request.headers.get("cf-connecting-ip") || "unknown";
    const bucket = `rl:${await sha256(salt + ip)}:${Math.floor(Date.now() / 1000 / WINDOW)}`;
    const count = parseInt((await env.INVITES.get(bucket)) || "0", 10);
    if (count >= LIMIT) return notFound();
    await env.INVITES.put(bucket, String(count + 1), { expirationTtl: WINDOW * 2 });

    let code = "";
    try { code = String((await request.json()).code || ""); } catch { return notFound(); }
    code = code.trim().toLowerCase();
    if (code.length < 6 || code.length > 64) return notFound();

    const entry = await env.INVITES.get(`i:${await sha256(salt + code)}`, "json");
    if (!entry || !entry.main) return notFound();
    if (entry.expires && Date.parse(entry.expires) <= Date.now()) return notFound();
    return reply(200, { main: entry.main, fallback: entry.fallback || "" });
  },
};
