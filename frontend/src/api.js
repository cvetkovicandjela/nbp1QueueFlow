export const API_URL = import.meta.env.VITE_API_URL || "http://localhost:5000";

async function request(path, options = {}) {
    const headers = { "Content-Type": "application/json" };

    const token = localStorage.getItem("queueflow_token");
    if (token) {
        headers["Authorization"] = "Bearer " + token;
    }

    let response;
    try {
        response = await fetch(API_URL + path, { ...options, headers });
    } catch {
        throw new Error("Server nije dostupan. Proverite da li je backend pokrenut.");
    }

    
    const text = await response.text();
    let data = null;
    if (text) {
        try {
            data = JSON.parse(text);
        } catch {
            data = text;
        }
    }

    if (!response.ok) {
        // sesija je istekla, vracamo korisnika na prijavu
        if (response.status === 401 && token && !path.startsWith("/api/auth/login")) {
            localStorage.removeItem("queueflow_token");
            localStorage.removeItem("queueflow_user");
            window.location.href = "/login";
        }

        if (typeof data === "string") throw new Error(data);
        throw new Error((data && data.title) || "Doslo je do greske.");
    }

    return data;
}

export const api = {
    get: (path) => request(path),
    post: (path, body) => request(path, { method: "POST", body: JSON.stringify(body) }),
    put: (path, body) => request(path, { method: "PUT", body: JSON.stringify(body) }),
    delete: (path) => request(path, { method: "DELETE" }),
};