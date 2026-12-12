import api from "./api";

export const checkout = async (paymentId) => {
  const response = await api.post("/transactions/checkout", {
    paymentId,
  });

  return response.data;
};

export const getTransactions = async () => {
  const response = await api.get("/transactions");

  return response.data;
};
