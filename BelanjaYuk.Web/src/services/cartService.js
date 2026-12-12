import api from "./api";

export const getCart = async () => {
  const response = await api.get("/cart");

  return response.data;
};

export const addToCart = async (productId, qty = 1) => {
  const response = await api.post("/cart", {
    productId,
    qty,
  });

  return response.data;
};

export const updateCart = async (cartId, qty) => {
  const response = await api.put(`/cart/${cartId}`, {
    qty,
  });

  return response.data;
};

export const removeFromCart = async (cartId) => {
  const response = await api.delete(`/cart/${cartId}`);

  return response.data;
};
