import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";

import { register } from "../api/authApi";
import { useAuth } from "../context/useAuth";

function Register() {
  const [form, setForm] = useState({
    fullName: "",
    username: "",
    email: "",
    phoneNumber: "",
    password: "",
    confirmPassword: "",
    address: "",
    idGender: "",
  });

  const [showPassword, setShowPassword] = useState(false);

  const [showConfirmPassword, setShowConfirmPassword] = useState(false);

  const [error, setError] = useState("");

  const [loading, setLoading] = useState(false);

  const { loginUser } = useAuth();

  const navigate = useNavigate();

  const handleChange = (e) => {
    const { name, value } = e.target;

    setForm((prev) => ({ ...prev, [name]: value }));
  };

  const validate = () => {
    if (!form.fullName.trim()) {
      setError("Nama lengkap wajib diisi.");
      return false;
    }

    if (!form.username.trim()) {
      setError("Username wajib diisi.");
      return false;
    }

    if (form.username.trim().length < 5 || form.username.trim().length > 30) {
      setError("Username harus 5-30 karakter.");
      return false;
    }

    if (!form.email.trim()) {
      setError("Email wajib diisi.");
      return false;
    }

    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

    if (!emailRegex.test(form.email.trim())) {
      setError("Format email tidak valid.");
      return false;
    }

    if (!form.phoneNumber.trim()) {
      setError("Nomor HP wajib diisi.");
      return false;
    }

    const phoneRegex = /^(\+62|62|0)[0-9]{9,13}$/;

    if (!phoneRegex.test(form.phoneNumber.trim())) {
      setError("Nomor HP tidak valid.");
      return false;
    }

    if (!form.password) {
      setError("Kata sandi wajib diisi.");
      return false;
    }

    if (form.password.length < 8) {
      setError("Kata sandi minimal 8 karakter.");
      return false;
    }

    if (form.password !== form.confirmPassword) {
      setError("Kata sandi tidak sama.");
      return false;
    }

    if (!form.idGender) {
      setError("Jenis kelamin wajib diisi.");
      return false;
    }

    if (form.address.trim() && form.address.trim().length < 10) {
      setError("Alamat minimal 10 karakter.");
      return false;
    }

    return true;
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    setError("");

    if (!validate()) {
      return;
    }

    try {
      setLoading(true);

      const data = await register({
        fullName: form.fullName.trim(),
        username: form.username.trim(),
        email: form.email.trim(),
        phoneNumber: form.phoneNumber.trim(),
        password: form.password,
        confirmPassword: form.confirmPassword,
        idGender: form.idGender,
        address: form.address.trim() || undefined,
      });

      loginUser({
        token: data.token,
        idUser: data.idUser,
        username: data.username,
        email: data.email,
        fullName: data.fullName,
        rememberMe: false,
      });

      navigate("/home");
    } catch (error) {
      setError(error.message || "Gagal membuat akun.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="auth-page">
      <div className="auth-card">
        <h1>BelanjaYuk</h1>

        <p className="auth-subtitle">Buat akun baru</p>

        {error && <div className="error-message">{error}</div>}

        <form onSubmit={handleSubmit}>
          <label>Nama Lengkap</label>

          <input
            type="text"
            name="fullName"
            value={form.fullName}
            onChange={handleChange}
            placeholder="Nama lengkap"
          />

          <label>Username</label>

          <input
            type="text"
            name="username"
            value={form.username}
            onChange={handleChange}
            placeholder="5-30 karakter"
          />

          <label>Email</label>

          <input
            type="email"
            name="email"
            value={form.email}
            onChange={handleChange}
            placeholder="email@contoh.com"
          />

          <label>Nomor HP</label>

          <input
            type="tel"
            name="phoneNumber"
            value={form.phoneNumber}
            onChange={handleChange}
            placeholder="081234567890"
          />

          <label>Kata Sandi</label>

          <div className="password-input">
            <input
              type={showPassword ? "text" : "password"}
              name="password"
              value={form.password}
              onChange={handleChange}
              placeholder="Minimal 8 karakter"
            />

            <button
              type="button"
              onClick={() => setShowPassword(!showPassword)}
            >
              {showPassword ? "Sembunyikan" : "Lihat"}
            </button>
          </div>

          <label>Konfirmasi Sandi</label>

          <div className="password-input">
            <input
              type={showConfirmPassword ? "text" : "password"}
              name="confirmPassword"
              value={form.confirmPassword}
              onChange={handleChange}
              placeholder="Ulangi kata sandi"
            />

            <button
              type="button"
              onClick={() => setShowConfirmPassword(!showConfirmPassword)}
            >
              {showConfirmPassword ? "Sembunyikan" : "Lihat"}
            </button>
          </div>

          <label>Jenis Kelamin</label>

          <select name="idGender" value={form.idGender} onChange={handleChange}>
            <option value="">Pilih jenis kelamin</option>
            <option value="G001">Laki-laki</option>
            <option value="G002">Perempuan</option>
          </select>

          <label>Alamat Utama (Opsional)</label>

          <textarea
            name="address"
            value={form.address}
            onChange={handleChange}
            placeholder="Alamat lengkap (minimal 10 karakter)"
          />

          <button type="submit" className="primary-button" disabled={loading}>
            {loading ? "Memproses..." : "Buat Akun"}
          </button>
        </form>

        <p className="auth-footer">
          Sudah punya akun? <Link to="/login">Masuk</Link>
        </p>
      </div>
    </div>
  );
}

export default Register;
