import { Routes, Route } from "react-router-dom";
import Navbar from "./components/Navbar.jsx";
import AdminRoute from "./components/AdminRoute.jsx";
import Home from "./pages/Home.jsx";
import TicketPage from "./pages/TicketPage.jsx";
import Profile from "./pages/Profile.jsx";
import Login from "./pages/Login.jsx";
import Register from "./pages/Register.jsx";
import AdminQueues from "./pages/AdminQueues.jsx";
import AdminQueue from "./pages/AdminQueue.jsx";
import AdminServices from "./pages/AdminServices.jsx";
import AdminHistory from "./pages/AdminHistory.jsx";

export default function App() {
    return (
        <>
            <Navbar />
            <main className="container">
                <Routes>
                    <Route path="/" element={<Home />} />
                    <Route path="/ticket/:id" element={<TicketPage />} />
                    <Route path="/profile" element={<Profile />} />
                    <Route path="/login" element={<Login />} />
                    <Route path="/register" element={<Register />} />

                    <Route path="/admin" element={<AdminRoute><AdminQueues /></AdminRoute>} />
                    <Route path="/admin/queue/:serviceId" element={<AdminRoute><AdminQueue /></AdminRoute>} />
                    <Route path="/admin/services" element={<AdminRoute><AdminServices /></AdminRoute>} />
                    <Route path="/admin/history" element={<AdminRoute><AdminHistory /></AdminRoute>} />
                </Routes>
            </main>
        </>
    );
}