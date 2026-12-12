/* eslint-disable react-refresh/only-export-components */
import { useState, useContext } from "react";

import { AuthContext } from "./AuthContext";

export function AuthProvider({ children }) {
  const [token, setToken] = useState(() => {
    const stored = localStorage.getItem("token");

    if (stored) {
      const rememberMe = localStorage.getItem("rememberMe") === "true";

      if (!rememberMe) {
        const loginTime = Number(localStorage.getItem("loginTime") || 0);

        if (Date.now() - loginTime > 24 * 60 * 60 * 1000) {
          localStorage.removeItem("token");
          localStorage.removeItem("user");
          localStorage.removeItem("loginTime");
          localStorage.removeItem("rememberMe");

          return null;
        }
      }

      return stored;
    }

    return null;
  });

  const [user, setUser] = useState(() => {
    const savedUser = localStorage.getItem("user");

    return savedUser ? JSON.parse(savedUser) : null;
  });

  const loginUser = (data) => {
    const rememberMe = data.rememberMe || false;

    localStorage.setItem("token", data.token);

    if (rememberMe) {
      localStorage.setItem("rememberMe", "true");
      localStorage.removeItem("loginTime");
    } else {
      localStorage.removeItem("rememberMe");
      localStorage.setItem("loginTime", String(Date.now()));
    }

    const userData = {
      idUser: data.idUser,
      username: data.username,
      email: data.email,
      fullName: data.fullName,
    };

    localStorage.setItem("user", JSON.stringify(userData));

    setUser(userData);
    setToken(data.token);
  };

  const logoutUser = () => {
    localStorage.removeItem("token");
    localStorage.removeItem("user");
    localStorage.removeItem("loginTime");
    localStorage.removeItem("rememberMe");

    setToken(null);
    setUser(null);
  };

  return (
    <AuthContext.Provider
      value={{
        token,
        user,
        isAuthenticated: !!token,
        loginUser,
        logoutUser,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  return useContext(AuthContext);
}
