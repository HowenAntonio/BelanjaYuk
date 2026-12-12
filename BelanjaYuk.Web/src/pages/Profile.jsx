import { useAuth } from "../context/useAuth";

function Profile() {
  const { user } = useAuth();

  return (
    <main className="page-container">
      <h1>Profil Saya</h1>

      <div className="profile-card">
        <div className="profile-field">
          <label>Nama Lengkap</label>
          <p>{user?.fullName || "-"}</p>
        </div>

        <div className="profile-field">
          <label>Username</label>
          <p>{user?.username || "-"}</p>
        </div>

        <div className="profile-field">
          <label>Email</label>
          <p>{user?.email || "-"}</p>
        </div>

        <div className="profile-field">
          <label>ID User</label>
          <p>{user?.idUser || "-"}</p>
        </div>
      </div>
    </main>
  );
}

export default Profile;
