export function productImages(product) {
  const raw = product?.image || product?.images || "";
  let values = raw;

  if (typeof raw === "string" && raw.trim().startsWith("[")) {
    try {
      values = JSON.parse(raw);
    } catch {
      values = [];
    }
  } else if (typeof raw === "string") {
    values = raw.split("|");
  }

  if (!Array.isArray(values)) return [];

  return [
    ...new Set(
      values
        .filter((value) => typeof value === "string")
        .map((value) => value.trim())
        .filter(Boolean),
    ),
  ];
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
