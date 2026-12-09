import { useState, useEffect } from 'react';
import Login from './pages/Login';
import { isAuthenticated, getUser, logout, getProductos } from './services/api';

function App() {
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(true);
  const [productos, setProductos] = useState([]);
  const [msg, setMsg] = useState('');

  useEffect(() => {
    if (isAuthenticated()) {
      setUser(getUser());
    }
    setLoading(false);
  }, []);

  useEffect(() => {
    if (user) {
      cargarProductos();
    }
  }, [user]);

  const cargarProductos = async () => {
    try {
      const data = await getProductos();
      setProductos(data);
      setMsg('');
    } catch (err) {
      setMsg('No se pudieron cargar los productos. ¿La API está corriendo?');
    }
  };

  const handleLoginSuccess = (data) => {
    setUser({
      nombre: data.nombre,
      email: data.email,
      rol: data.rol,
    });
  };

  const handleLogout = () => {
    logout();
    setUser(null);
    setProductos([]);
  };

  if (loading) {
    return (
      <div className="min-h-screen flex items-center justify-center">
        <p className="text-gray-500">Cargando...</p>
      </div>
    );
  }

  if (!user) {
    return <Login onLoginSuccess={handleLoginSuccess} />;
  }

  return (
    <div className="min-h-screen bg-gray-100">
      {/* Header */}
      <header className="bg-white shadow">
        <div className="max-w-5xl mx-auto px-4 py-4 flex justify-between items-center">
          <h1 className="text-xl font-bold text-blue-600">MypeChat</h1>
          <div className="flex items-center gap-4">
            <span className="text-sm text-gray-600">
              Hola, <strong>{user.nombre}</strong>
            </span>
            <button
              onClick={handleLogout}
              className="text-sm bg-red-500 text-white px-3 py-1.5 rounded hover:bg-red-600"
            >
              Cerrar sesión
            </button>
          </div>
        </div>
      </header>

      {/* Contenido */}
      <main className="max-w-5xl mx-auto px-4 py-8">
        <div className="bg-white rounded-lg shadow p-6 mb-6">
          <h2 className="text-2xl font-semibold mb-1">
            Panel de Administración
          </h2>
          <p className="text-gray-500 text-sm">
            Gestiona tus productos, clientes y pedidos.
          </p>
        </div>

        {/* Productos */}
        <div className="bg-white rounded-lg shadow p-6">
          <div className="flex justify-between items-center mb-4">
            <h3 className="text-lg font-semibold">Productos</h3>
            <button
              onClick={cargarProductos}
              className="text-sm bg-blue-600 text-white px-3 py-1.5 rounded hover:bg-blue-700"
            >
              Actualizar
            </button>
          </div>

          {msg && (
            <p className="text-red-500 text-sm mb-4">{msg}</p>
          )}

          {productos.length === 0 ? (
            <p className="text-gray-400 text-sm">
              No hay productos todavía. Puedes crearlos desde la API o Postman.
            </p>
          ) : (
            <div className="overflow-x-auto">
              <table className="w-full text-sm">
                <thead>
                  <tr className="border-b text-left text-gray-500">
                    <th className="py-2 pr-4">ID</th>
                    <th className="py-2 pr-4">Nombre</th>
                    <th className="py-2 pr-4">Precio</th>
                    <th className="py-2 pr-4">Stock</th>
                    <th className="py-2">Activo</th>
                  </tr>
                </thead>
                <tbody>
                  {productos.map((p) => (
                    <tr key={p.id} className="border-b last:border-0">
                      <td className="py-2 pr-4">{p.id}</td>
                      <td className="py-2 pr-4 font-medium">{p.nombre}</td>
                      <td className="py-2 pr-4">${p.precio}</td>
                      <td className="py-2 pr-4">{p.stock}</td>
                      <td className="py-2">
                        {p.activo ? (
                          <span className="text-green-600">Sí</span>
                        ) : (
                          <span className="text-red-500">No</span>
                        )}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>
      </main>
    </div>
  );
}

export default App;
