import { post } from "./apiClient";

export async function login(identifier, password, rememberMe = false) {
  const response = await post("/auth/login", {
    identifier,
    password,
    rememberMe,
  });

  const data = response ?? {};

  if (data.token) {
    localStorage.setItem("token", data.token);
  }

  return data;
}

export async function register(data) {
  const response = await post("/auth/register", data);

  return response ?? {};
}

export function logout() {
  localStorage.removeItem("token");
  localStorage.removeItem("user");
  localStorage.removeItem("loginTime");
  localStorage.removeItem("rememberMe");
}

export function getToken() {
  return localStorage.getItem("token");
}

export function getCurrentUser() {
  const user = localStorage.getItem("user");

  if (!user) {
    return null;
  }

  try {
    return JSON.parse(user);
  } catch {
    return null;
  }
}

export function isLoggedIn() {
  return !!localStorage.getItem("token");
}
