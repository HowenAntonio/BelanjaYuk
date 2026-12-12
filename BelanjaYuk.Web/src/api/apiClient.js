const API_BASE_URL = import.meta.env.PROD
  ? "/api/v1"
  : "https://localhost:7125/api/v1";

async function request(endpoint, options = {}) {
  const token = localStorage.getItem("token");

  const headers = {
    "Content-Type": "application/json",
    ...(options.headers || {}),
  };

  if (token) {
    headers.Authorization = `Bearer ${token}`;
  }

  const response = await fetch(`${API_BASE_URL}${endpoint}`, {
    ...options,
    headers,
  });

  if (response.status === 401) {
    localStorage.removeItem("token");
    localStorage.removeItem("user");
    localStorage.removeItem("loginTime");
    localStorage.removeItem("rememberMe");

    throw new Error("Sesi login telah berakhir.");
  }

  if (!response.ok) {
    // eslint-disable-next-line no-useless-assignment
    let parsed = null;

    try {
      parsed = await response.json();
    } catch {
      parsed = null;
    }

    const message =
      parsed?.message ||
      parsed?.title ||
      parsed?.error ||
      "Terjadi kesalahan pada server.";

    throw new Error(message);
  }

  try {
    return await response.json();
  } catch {
    return null;
  }
}

export async function get(endpoint) {
  return request(endpoint, {
    method: "GET",
  });
}

export async function post(endpoint, body) {
  return request(endpoint, {
    method: "POST",
    body: JSON.stringify(body),
  });
}

export async function put(endpoint, body) {
  return request(endpoint, {
    method: "PUT",
    body: JSON.stringify(body),
  });
}

export async function del(endpoint) {
  return request(endpoint, {
    method: "DELETE",
  });
}
