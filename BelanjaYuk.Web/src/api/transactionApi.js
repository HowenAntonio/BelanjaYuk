import { get, post } from "./apiClient";

export async function getTransactions() {
  const response = await get("/transactions");

  return Array.isArray(response) ? response : [];
}

export async function checkout(idPayment) {
  const response = await post("/transactions/checkout", {
    idPayment,
  });

  return response ?? {};
}
