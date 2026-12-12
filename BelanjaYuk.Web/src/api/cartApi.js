import { get, post, put, del } from "./apiClient";

export async function getCart() {
  const response = await get("/cart");

  return response ?? {};
}

export async function addToCart(idProduct, qty = 1) {
  const response = await post("/cart", {
    idProduct,
    qty,
  });

  return response ?? {};
}

export async function updateCart(idBuyerCart, qty) {
  const response = await put(`/cart/${idBuyerCart}`, {
    qty,
  });

  return response ?? {};
}

export async function removeFromCart(idBuyerCart) {
  const response = await del(`/cart/${idBuyerCart}`);

  return response ?? {};
}
