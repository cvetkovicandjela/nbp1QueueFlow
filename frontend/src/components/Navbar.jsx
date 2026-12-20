import { Link, useNavigate } from "react-router-dom";
import { useAuth } from "../AuthContext.jsx";

export default function Navbar() {
    const { user, logout } = useAuth();
    const navigate = useNavigate();

    const handleLogout = async () => {
        await logout();
        navigate("/");
    };

    return (
        <nav className="navbar">
            <Link to="/" className="brand">🎫 QueueFlow</Link>

            <div className="nav-links">
                <Link to="/">Usluge</Link>
                {user && <Link to="/profile">Moj profil</Link>}
                {user && user.role === "ADMIN" && (
                    <>
                        <Link to="/admin">Redovi</Link>
                        <Link to="/admin/services">Upravljanje uslugama</Link>
                        <Link to="/admin/history">Istorija tiketa</Link>
                    </>
                )}
            </div>

            <div className="nav-user">
                {user ? (
                    <>
                        <span>{user.name}</span>
                        <button className="secondary" onClick={handleLogout}>Odjava</button>
                    </>
                ) : (
                    <>
                        <Link to="/login">Prijava</Link>
                        <Link to="/register">Registracija</Link>
                    </>
                )}
            </div>
        </nav>
    );
}