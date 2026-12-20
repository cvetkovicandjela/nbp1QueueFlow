import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { useAuth } from "../AuthContext.jsx";

export default function Register() {
    const { register } = useAuth();
    const navigate = useNavigate();

    const [name, setName] = useState("");
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [error, setError] = useState("");

    const handleSubmit = async (e) => {
        e.preventDefault();
        setError("");
        try {
            await register(name, email, password);
            navigate("/");
        } catch (err) {
            setError(err.message);
        }
    };

    return (
        <div className="form-box">
            <h2>Registracija</h2>
            <form onSubmit={handleSubmit}>
                <div className="form-row">
                    <label>Ime i prezime</label>
                    <input value={name} onChange={(e) => setName(e.target.value)} required />
                </div>
                <div className="form-row">
                    <label>Email</label>
                    <input type="email" value={email} onChange={(e) => setEmail(e.target.value)} required />
                </div>
                <div className="form-row">
                    <label>Lozinka (najmanje 6 karaktera)</label>
                    <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} required />
                </div>
                {error && <p className="error">{error}</p>}
                <button type="submit">Registruj se</button>
            </form>
            <p className="muted">Već imate nalog? <Link to="/login">Prijavite se</Link></p>
        </div>
    );
}