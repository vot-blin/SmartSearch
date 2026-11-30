export function productSubcategories(product) {
  return [...new Set([
    product?.subCategory1Ru || product?.subCategory1,
    product?.subCategory2Ru || product?.subCategory2,
    product?.subCategory3Ru || product?.subCategory3,
  ].filter(Boolean))];
}

function imageList(raw) {
  if (Array.isArray(raw)) {
    return raw
      .filter((image) => typeof image === "string")
      .map((image) => image.trim())
      .filter(Boolean);
  }
  if (typeof raw !== "string") return [];

  const value = raw.trim();
  if (value.startsWith("[")) {
    try {
      return imageList(JSON.parse(value));
    } catch {
      return [];
    }
  }
  return imageList(value.split("|"));
}

export function productImages(product) {
  return [...new Set([
    ...imageList(product?.details?.images),
    ...imageList(product?.image),
    ...imageList(product?.images),
  ])];
}

export function productImage(product) {
  return productImages(product)[0] || "";
}

export function priceLabel(product) {
  const amount = Number(product?.price);
  if (!Number.isFinite(amount)) return "Цена не указана";
  const currency = product.currency || "RUB";
  try {
    return new Intl.NumberFormat("ru-RU", {
      style: "currency",
      currency,
      minimumFractionDigits: 0,
      maximumFractionDigits: 2,
    }).format(amount);
  } catch {
    return `${amount.toLocaleString("ru-RU")} ${currency}`;
  }
}
