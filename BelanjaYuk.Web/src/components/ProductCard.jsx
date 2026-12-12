function ProductCard({ product, onAddToCart }) {
  const price = Number(product.price || 0);
  const discount = Number(product.discountProduct || 0);

  const finalPrice = Math.max(price - discount, 0);

  const image = product.image || "";

  return (
    <div className="product-card">
      <img src={image} alt={product.productName} className="product-image" />

      <div className="product-content">
        <span className="product-category">{product.category}</span>

        <h3>{product.productName}</h3>

        <p className="product-description">{product.productDesc}</p>

        <div className="product-price">
          {discount > 0 && (
            <span className="original-price">
              Rp {price.toLocaleString("id-ID")}
            </span>
          )}

          <strong>Rp {finalPrice.toLocaleString("id-ID")}</strong>
        </div>

        <p className="product-stock">Stok: {product.qty}</p>

        <button
          className="btn-primary"
          onClick={() => onAddToCart(product.idProduct)}
          disabled={!product.qty || product.qty <= 0}
        >
          + Tambah ke Keranjang
        </button>
      </div>
    </div>
  );
}

export default ProductCard;
