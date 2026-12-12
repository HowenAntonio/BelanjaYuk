import { get } from "./apiClient";

export async function getCategories() {
  const response = await get("/categories");

  return response?.data ?? response;
}
