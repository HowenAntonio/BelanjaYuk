import { useEffect, useState } from "react";

import {
  getProducts,
  searchProducts,
  getProductsByCategory,
} from "../api/productApi";

import { getCategories } from "../api/categoryApi";

import { addToCart } from "../api/cartApi";

import { useAuth } from "../context/useAuth";

import ProductCard from "../components/ProductCard";
import Loading from "../components/Loading";

function Home() {
  const [products, setProducts] = useState([]);
  const [categories, setCategories] = useState([]);

  const [search, setSearch] = useState("");
  const [selectedCategory, setSelectedCategory] = useState("");

  const [loading, setLoading] = useState(true);

  const { user } = useAuth();

  useEffect(() => {
    loadInitialData();
  }, []);

  async function loadInitialData() {
    try {
      setLoading(true);

      const [productData, categoryData] = await Promise.all([
        getProducts(),
        getCategories(),
      ]);

      setProducts(Array.isArray(productData) ? productData : []);
      setCategories(Array.isArray(categoryData) ? categoryData : []);
    } catch (error) {
      console.error(error);
      alert(error.message);
    } finally {
      setLoading(false);
    }
  }

  async function handleSearch(e) {
    e.preventDefault();

    const trimmed = search.trim();

    if (!trimmed) {
      loadInitialData();
      return;
    }

    if (/[<>{}]/.test(trimmed)) {
      alert("Pencarian tidak boleh mengandung simbol <>/{}.");
      return;
    }

    try {
      setLoading(true);

      const data = await searchProducts(trimmed);

      setProducts(Array.isArray(data) ? data : []);
    } catch (error) {
      console.error(error);
      alert(error.message);
    } finally {
      setLoading(false);
    }
  }

  async function handleCategory(categoryId) {
    setSelectedCategory(categoryId);

    try {
      setLoading(true);

      if (!categoryId) {
        const data = await getProducts();

        setProducts(Array.isArray(data) ? data : []);

        return;
      }

      const data = await getProductsByCategory(categoryId);

      setProducts(Array.isArray(data) ? data : []);
    } catch (error) {
      console.error(error);
      alert(error.message);
    } finally {
      setLoading(false);
    }
  }

  async function handleAddToCart(productId) {
    try {
      await addToCart(productId, 1);

      alert("Barang ditambahkan ke keranjang.");
    } catch (error) {
      console.error(error);
      alert(error.message);
    }
  }

  return (
    <main className="page-container">
      <section className="hero">
        <h1>BelanjaYuk</h1>

        <p>Belanja mudah, cepat, dan nyaman.</p>

        <form className="search-form" onSubmit={handleSearch}>
          <input
            type="text"
            placeholder="Cari produk..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />

          <button type="submit" disabled={!search.trim()}>
            Cari
          </button>
        </form>
      </section>

      <section className="user-card-section">
        <div className="user-card">
          <div className="user-avatar">
            {user?.fullName?.charAt(0)?.toUpperCase() || "U"}
          </div>

          <div className="user-info">
            <strong>{user?.fullName || "User"}</strong>

            <p>{user?.email || ""}</p>
          </div>

          <div className="user-actions">
            <button
              className="btn-secondary"
              onClick={() => (window.location.href = "/profile")}
            >
              Profil
            </button>

            <button
              className="btn-secondary"
              onClick={() => (window.location.href = "/orders")}
            >
              Lihat Pesanan
            </button>
          </div>
        </div>
      </section>

      <section className="category-section">
        <button
          className={!selectedCategory ? "active" : ""}
          onClick={() => handleCategory("")}
        >
          Semua
        </button>

        {categories.map((category) => (
          <button
            key={category.idCategory}
            className={selectedCategory === category.idCategory ? "active" : ""}
            onClick={() => handleCategory(category.idCategory)}
          >
            {category.categoryName}
          </button>
        ))}
      </section>

      <section>
        <h2>Produk</h2>

        {loading ? (
          <Loading />
        ) : products.length === 0 ? (
          <div className="empty-state">Produk tidak ditemukan.</div>
        ) : (
          <div className="product-grid">
            {products.map((product) => (
              <ProductCard
                key={product.idProduct}
                product={product}
                onAddToCart={handleAddToCart}
              />
            ))}
          </div>
        )}
      </section>
    </main>
  );
}

export default Home;
