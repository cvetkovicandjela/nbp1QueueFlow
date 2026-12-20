import { createContext, useContext, useState } from "react";
import { api } from "./api.js";

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
    const [user, setUser] = useState(() => {
        const saved = localStorage.getItem("queueflow_user");
        return saved ? JSON.parse(saved) : null;
    });

    const login = async (email, password) => {
        const data = await api.post("/api/auth/login", { email, password });
        localStorage.setItem("queueflow_token", data.token);
        localStorage.setItem("queueflow_user", JSON.stringify(data.user));
        setUser(data.user);
    };

    const register = async (name, email, password) => {
        await api.post("/api/auth/register", { name, email, password });
        await login(email, password);
    };

    const logout = async () => {
        try {
            await api.post("/api/auth/logout");
        } catch {
            // ako server ne odgovori, svejedno brisemo lokalne podatke
        }
        localStorage.removeItem("queueflow_token");
        localStorage.removeItem("queueflow_user");
        setUser(null);
    };

    // posle izmene imena u profilu
    const updateUser = (newUser) => {
        localStorage.setItem("queueflow_user", JSON.stringify(newUser));
        setUser(newUser);
    };

    return (
        <AuthContext.Provider value={{ user, login, register, logout, updateUser }}>
            {children}
        </AuthContext.Provider>
    );
}

export const useAuth = () => useContext(AuthContext);