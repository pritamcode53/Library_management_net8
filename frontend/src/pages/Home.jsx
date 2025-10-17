// src/pages/Home.jsx
import React, { useEffect, useState } from "react";
import axios from "axios";
import Header from "../components/Header";
import ItemList from "../components/ItemList";
import { BOOK_ALL, SEARCH_BOOK } from "../api/apiConstants";

const Home = () => {
  const [items, setItems] = useState([]);
  const [loading, setLoading] = useState(true);
  const [searchTerm, setSearchTerm] = useState("");

  // ✅ Fetch books (either all or search results)
  const fetchBooks = async (query = "") => {
    setLoading(true);
    try {
      let response;
      if (query.trim()) {
        // Search endpoint
        response = await axios.get(SEARCH_BOOK, {
          params: { name: query },
          withCredentials: true,
        });

        // 🧠 Handle both array or single object response
        const data = Array.isArray(response.data)
          ? response.data
          : response.data
          ? [response.data]
          : [];
        setItems(data);
      } else {
        // All books
        response = await axios.get(BOOK_ALL, { withCredentials: true });
        setItems(response.data);
      }
    } catch (error) {
      console.error("Error fetching books:", error);
    } finally {
      setLoading(false);
    }
  };

  // ✅ Fetch all books on first render
  useEffect(() => {
    fetchBooks();
  }, []);

  // ✅ Handle form submit (prevents reload)
  const handleSearch = (e) => {
    e.preventDefault();
    fetchBooks(searchTerm);
  };

  return (
    <div className="h-screen">
      <Header />
      <main className="p-8">
        <h1 className="text-2xl font-bold mb-4">Recommended Books</h1>

        {/* ✅ Search Form */}
        <form onSubmit={handleSearch} className="mb-4 flex">
          <input
            type="text"
            placeholder="Search books by name..."
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
            className="border rounded px-3 py-2 flex-grow"
          />
          <button
            type="submit"
            className="ml-2 px-4 py-2 bg-blue-500 text-white rounded"
          >
            Search
          </button>
        </form>

        {/* ✅ Book List */}
        {loading ? (
          <p>Loading...</p>
        ) : items.length > 0 ? (
          <ItemList items={items} />
        ) : (
          <p>No books found.</p>
        )}
      </main>
    </div>
  );
};

export default Home;
