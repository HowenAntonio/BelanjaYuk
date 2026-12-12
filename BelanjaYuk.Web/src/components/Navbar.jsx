import { Link, useNavigate } from "react-router-dom";
import { useAuth } from "../context/useAuth";

function Navbar() {
  const { user, logoutUser, isAuthenticated } = useAuth();

  const navigate = useNavigate();

  const handleLogout = () => {
    logoutUser();
    navigate("/login");
  };

  return (
    <nav className="navbar">
      <div className="navbar-container">
        <Link to="/home" className="logo">
          BelanjaYuk
        </Link>

        {isAuthenticated && (
          <div className="nav-links">
            <Link to="/home">Beranda</Link>

            <Link to="/cart">Keranjang</Link>

            <Link to="/orders">Pesanan</Link>

            <Link to="/profile">Profil</Link>

            <span className="username">{user?.fullName || "User"}</span>

            <button onClick={handleLogout} className="logout-button">
              Keluar
            </button>
          </div>
        )}
      </div>
    </nav>
  );
}

export default Navbar;
