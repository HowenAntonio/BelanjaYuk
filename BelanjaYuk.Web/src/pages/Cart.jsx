import { useEffect, useState } from "react";

import { getCart, updateCart, removeFromCart } from "../api/cartApi";

import { getPayments } from "../api/paymentApi";

import { checkout } from "../api/transactionApi";

import Loading from "../components/Loading";

function Cart() {
  const [cart, setCart] = useState(null);
  const [payments, setPayments] = useState([]);

  const [selectedPayment, setSelectedPayment] = useState("");

  const [loading, setLoading] = useState(true);
  const [checkoutLoading, setCheckoutLoading] = useState(false);

  async function loadData() {
    try {
      setLoading(true);

      const [cartData, paymentData] = await Promise.all([
        getCart(),
        getPayments(),
      ]);

      setCart(
        cartData || {
          items: [],
          subtotal: 0,
          totalDiscount: 0,
          shippingCost: 0,
          total: 0,
        },
      );
      setPayments(Array.isArray(paymentData) ? paymentData : []);
    } catch (error) {
      console.error(error);
      alert(error.message);
    } finally {
      setLoading(false);
    }
  }

  async function changeQuantity(item, quantity) {
    if (quantity < 1 || quantity > 99) {
      return;
    }

    try {
      const updated = await updateCart(item.idBuyerCart, quantity);

      setCart(
        updated || {
          items: [],
          subtotal: 0,
          totalDiscount: 0,
          shippingCost: 0,
          total: 0,
        },
      );
    } catch (error) {
      console.error(error);
      alert(error.message);
    }
  }

  async function removeItem(id) {
    try {
      await removeFromCart(id);

      setCart((current) => {
        const updated = { ...current };
        updated.items = (current.items || []).filter(
          (item) => item.idBuyerCart !== id,
        );
        return updated;
      });
    } catch (error) {
      console.error(error);
      alert(error.message);
    }
  }

  async function handleCheckout() {
    if (!cart || !cart.items || cart.items.length === 0) {
      alert("Keranjang kosong.");
      return;
    }

    if (!selectedPayment) {
      alert("Silakan pilih metode pembayaran.");
      return;
    }

    try {
      setCheckoutLoading(true);

      await checkout(selectedPayment);

      alert("Checkout berhasil.");

      setCart({
        items: [],
        subtotal: 0,
        totalDiscount: 0,
        shippingCost: 0,
        total: 0,
      });
      setSelectedPayment("");
    } catch (error) {
      console.error(error);
      alert(error.message);
    } finally {
      setCheckoutLoading(false);
    }
  }

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect
    loadData();
  }, []);

  const items = cart?.items || [];

  const subtotal = Number(cart?.subtotal || 0);
  const totalDiscount = Number(cart?.totalDiscount || 0);
  const shippingCost = Number(cart?.shippingCost || 0);

  if (loading) {
    return <Loading />;
  }

  return (
    <main className="page-container">
      <h1>Keranjang Belanja</h1>

      {items.length === 0 ? (
        <div className="empty-state">Keranjang kosong.</div>
      ) : (
        <div className="cart-layout">
          <section className="cart-items">
            {items.map((item) => (
              <div className="cart-item" key={item.idBuyerCart}>
                <img src={item.image} alt={item.productName} />

                <div className="cart-item-info">
                  <h3>{item.productName}</h3>

                  <p>
                    Harga asli: Rp{" "}
                    {Number(item.price || 0).toLocaleString("id-ID")}
                  </p>

                  <p>
                    Harga setelah diskon:{" "}
                    <strong>
                      Rp{" "}
                      {Number(item.priceAfterDiscount || 0).toLocaleString(
                        "id-ID",
                      )}
                    </strong>
                  </p>

                  <div className="quantity-control">
                    <button onClick={() => changeQuantity(item, item.qty - 1)}>
                      -
                    </button>

                    <span>{item.qty}</span>

                    <button onClick={() => changeQuantity(item, item.qty + 1)}>
                      +
                    </button>
                  </div>

                  <button
                    className="btn-danger"
                    onClick={() => removeItem(item.idBuyerCart)}
                  >
                    Hapus
                  </button>
                </div>

                <strong>
                  Rp {Number(item.subtotal || 0).toLocaleString("id-ID")}
                </strong>
              </div>
            ))}
          </section>

          <aside className="cart-summary">
            <h2>Ringkasan Pembayaran</h2>

            <div className="summary-row">
              <span>Subtotal</span>

              <strong>Rp {subtotal.toLocaleString("id-ID")}</strong>
            </div>

            <div className="summary-row">
              <span>Total Diskon</span>

              <strong>Rp {totalDiscount.toLocaleString("id-ID")}</strong>
            </div>

            <div className="summary-row">
              <span>Biaya Pengiriman</span>

              <strong>Rp {shippingCost.toLocaleString("id-ID")}</strong>
            </div>

            <hr />

            <h3>Metode Pembayaran</h3>

            {payments.map((payment) => (
              <label key={payment.idPayment} className="payment-option">
                <input
                  type="radio"
                  name="payment"
                  value={payment.idPayment}
                  checked={selectedPayment === payment.idPayment}
                  onChange={(e) => setSelectedPayment(e.target.value)}
                />

                {payment.paymentName}
              </label>
            ))}

            <button
              className="btn-primary checkout-button"
              disabled={
                items.length === 0 || !selectedPayment || checkoutLoading
              }
              onClick={handleCheckout}
            >
              {checkoutLoading ? "Memproses..." : "Beli Barang"}
            </button>
          </aside>
        </div>
      )}
    </main>
  );
}

export default Cart;
