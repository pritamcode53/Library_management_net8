// src/components/ItemList.jsx
import React from "react";

const ItemListAdmin = ({ items, onEdit, onDelete }) => {
  // Detect image type from Base64 header
  const getImageType = (base64) => {
    if (!base64) return "jpeg"; // default
    const header = base64.substring(0, 5);
    if (header.startsWith("/9j/")) return "jpeg"; // jpg/jpeg
    if (header.startsWith("iVBOR")) return "png"; // png
    return "jpeg"; // fallback
  };

  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-6">
      {items.map((item) => {
        const imageType = getImageType(item.coverImageBase64);

        return (
          <div
            key={item.id}
            className="bg-white rounded-lg shadow hover:shadow-lg transition overflow-hidden"
          >
            {/* Cover Image */}
            {item.coverImageBase64 ? (
              <img
                src={`data:image/${imageType};base64,${item.coverImageBase64}`}
                alt={item.title}
                className="w-full h-48 object-cover"
              />
            ) : (
              <div className="w-full h-48 bg-gray-200 flex items-center justify-center text-gray-400">
                No Image
              </div>
            )}

            {/* Book Details */}
            <div className="p-4">
              <h3 className="text-lg font-bold mb-1">{item.title}</h3>
              {item.author && <p className="text-gray-600">{item.author}</p>}
              {item.publishedYear && <p className="text-gray-500 text-sm">{item.publishedYear}</p>}

              {/* Buttons */}
              <div className="mt-4 flex gap-2">
                <button
                  onClick={() => onEdit(item)}
                  className="flex-1 px-3 py-1 bg-yellow-500 text-white rounded hover:bg-yellow-600 transition"
                >
                  Edit
                </button>
                <button
                  onClick={() => onDelete(item.id)}
                  className="flex-1 px-3 py-1 bg-red-600 text-white rounded hover:bg-red-700 transition"
                >
                  Delete
                </button>
              </div>
            </div>
          </div>
        );
      })}
    </div>
  );
};

export default ItemListAdmin;
