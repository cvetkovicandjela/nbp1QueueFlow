import { Link } from "react-router-dom";
import { useAuth } from "../AuthContext.jsx";

export default function AdminRoute({ children }) {
    const { user } = useAuth();

    if (!user) {
        return <p className="info">Potrebno je da se <Link to="/login">prijavite</Link>.</p>;
    }

    if (user.role !== "ADMIN") {
        return <p className="error">Samo administrator ima pristup ovoj stranici.</p>;
    }

    return children;
}