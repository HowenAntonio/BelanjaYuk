import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";

import { login } from "../api/authApi";
import { useAuth } from "../context/useAuth";

function Login() {
  const [identifier, setIdentifier] = useState("");
  const [password, setPassword] = useState("");

  const [showPassword, setShowPassword] = useState(false);

  const [rememberMe, setRememberMe] = useState(false);

  const [error, setError] = useState("");

  const [loading, setLoading] = useState(false);

  const { loginUser } = useAuth();

  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();

    setError("");

    if (!identifier.trim()) {
      setError("Email atau nomor HP wajib diisi.");
      return;
    }

    if (!password) {
      setError("Kata sandi wajib diisi.");
      return;
    }

    try {
      setLoading(true);

      const data = await login(identifier, password, rememberMe);

      loginUser({ ...data, rememberMe });

      navigate("/home");
    } catch (error) {
      setError(error.message || "Email/nomor HP atau kata sandi salah.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="auth-page">
      <div className="auth-card">
        <h1>BelanjaYuk</h1>

        <p className="auth-subtitle">Masuk ke akun kamu</p>

        {error && <div className="error-message">{error}</div>}

        <form onSubmit={handleSubmit}>
          <label>Email atau Nomor HP</label>

          <input
            type="text"
            value={identifier}
            onChange={(e) => setIdentifier(e.target.value)}
            placeholder="Masukkan email atau nomor HP"
          />

          <label>Kata Sandi</label>

          <div className="password-input">
            <input
              type={showPassword ? "text" : "password"}
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              placeholder="Masukkan kata sandi"
            />

            <button
              type="button"
              onClick={() => setShowPassword(!showPassword)}
            >
              {showPassword ? "Sembunyikan" : "Lihat"}
            </button>
          </div>

          <label className="remember">
            <input
              type="checkbox"
              checked={rememberMe}
              onChange={(e) => setRememberMe(e.target.checked)}
            />
            Ingat saya
          </label>

          <button type="submit" className="primary-button" disabled={loading}>
            {loading ? "Memproses..." : "Masuk"}
          </button>
        </form>

        <p className="auth-footer">
          Belum punya akun? <Link to="/register">Buat Akun</Link>
        </p>
      </div>
    </div>
  );
}

export default Login;
