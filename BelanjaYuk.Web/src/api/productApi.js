import { get } from "./apiClient";

export async function getProducts() {
  const response = await get("/products");

  return response?.data ?? response ?? [];
}

export async function getProductById(id) {
  const response = await get(`/products/${id}`);

  return response ?? {};
}

export async function searchProducts(keyword) {
  const response = await get(`/products?search=${encodeURIComponent(keyword)}`);

  return response?.data ?? response ?? [];
}

export async function getProductsByCategory(categoryId) {
  const response = await get(
    `/products?categoryId=${encodeURIComponent(categoryId)}`,
  );

  return response?.data ?? response ?? [];
}
