import api from "./api";

export const getProducts = async () => {
  const response = await api.get("/products");

  return response.data;
};

export const searchProducts = async (keyword) => {
  const response = await api.get(
    `/products?search=${encodeURIComponent(keyword)}`,
  );

  return response.data;
};
