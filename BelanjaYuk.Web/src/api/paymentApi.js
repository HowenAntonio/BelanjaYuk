import { get } from "./apiClient";

export async function getPayments() {
  const response = await get("/payments");

  return response?.data ?? response;
}
