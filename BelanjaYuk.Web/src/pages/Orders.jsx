import { useEffect, useState } from "react";

import { getTransactions } from "../api/transactionApi";

import Loading from "../components/Loading";

function Orders() {
  const [orders, setOrders] = useState([]);
  const [loading, setLoading] = useState(true);

  async function loadOrders() {
    try {
      const data = await getTransactions();

      setOrders(Array.isArray(data) ? data : []);
    } catch (error) {
      console.error(error);
      alert(error.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    loadOrders();
  }, []);

  if (loading) {
    return <Loading />;
  }

  return (
    <main className="page-container">
      <h1>Pesanan Saya</h1>

      {orders.length === 0 ? (
        <div className="empty-state">Belum ada pesanan.</div>
      ) : (
        <div className="orders">
          {orders.map((order) => (
            <div className="order-card" key={order.idBuyerTransaction}>
              <div>
                <strong>{order.idBuyerTransaction}</strong>

                <p>Pembayaran: {order.payment}</p>

                {order.details && order.details.length > 0 && (
                  <ul>
                    {order.details.map((detail) => (
                      <li key={detail.idProduct}>
                        {detail.productName} x{detail.qty}
                      </li>
                    ))}
                  </ul>
                )}
              </div>

              <strong>
                Rp {Number(order.finalPrice || 0).toLocaleString("id-ID")}
              </strong>
            </div>
          ))}
        </div>
      )}
    </main>
  );
}

export default Orders;
