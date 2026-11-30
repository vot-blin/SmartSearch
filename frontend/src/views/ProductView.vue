<template>
  <div class="page">
    <RouterLink :to="returnLink.to" custom v-slot="{ href, navigate }">
      <a :href="href" class="back-link" @click="returnToList($event, navigate)">
        <AppIcon name="back" /> {{ returnLink.label }}
      </a>
    </RouterLink>
    <div v-if="loading" class="loading-state" role="status">
      <div class="spinner"></div>
      <p>Загружаем товар…</p>
    </div>
    <div v-else-if="error" class="empty-state" role="alert">
      <h1 class="page-title">{{ error }}</h1>
      <button class="button-primary" @click="load">Попробовать снова</button>
    </div>
    <article v-else-if="product" class="product-detail-page">
      <div class="product-detail">
        <ProductGallery :key="product.id" :product="product" />
        <div>
          <span class="category-tag">{{
            product.category || "Каталог SmartSearch"
          }}</span>
          <h1 class="page-title">{{ product.title }}</h1>
          <ProductRating :rating="product.avgRatings" :count="product.ratingsCount" />
          <p class="detail-price">{{ priceLabel(product) }}</p>
          <dl v-if="specs.length" class="detail-specs">
            <div v-for="[label, value] in specs" :key="label">
              <dt>{{ label }}</dt>
              <dd>{{ value }}</dd>
            </div>
          </dl>
          <div class="detail-purchase">
            <button
              type="button"
              class="button-primary detail-add-button"
              :class="{ 'is-added': added }"
              @click="add"
            >
              <AppIcon :name="added ? 'check' : 'bag'" />{{
                added ? "Добавлено в корзину" : "Добавить в корзину"
              }}
            </button>
            <p class="added-msg" aria-live="polite">
              {{
                added
                  ? "Товар сохранён. Ты можешь изменить количество в корзине."
                  : ""
              }}
            </p>
          </div>
        </div>
      </div>
      <section class="section-box detail-description-panel" aria-labelledby="product-description-title">
        <h2 id="product-description-title">Описание товара</h2>
        <p class="detail-description">
          {{
            product.description?.trim() || "Описание этого товара пока не добавлено."
          }}
        </p>
      </section>
    </article>
  </div>
</template>
<script setup>
import { ref, computed, watch } from "vue";
import { useRoute, useRouter } from "vue-router";
import { productsApi } from "@/api/products";
import { useCartStore } from "@/stores/cart";
import { priceLabel, productSubcategories } from "@/utils/products";
import ProductGallery from "@/components/ProductGallery.vue";
import ProductRating from "@/components/ProductRating.vue";
import AppIcon from "@/components/AppIcon.vue";
const route = useRoute(),
  router = useRouter(),
  cart = useCartStore();
const product = ref(null),
  loading = ref(false),
  error = ref(""),
  added = ref(false);
let request = 0;
const returnLabels = new Map([
  ["home", "В каталог"],
  ["search", "К результатам поиска"],
  ["ai-search", "К умному поиску"],
  ["cart", "В корзину"],
]);
const returnLink = computed(() => {
  const previousPath = router.options.history.state.back;
  if (typeof previousPath === "string" && previousPath.startsWith("/") &&
      !previousPath.startsWith("//") && previousPath !== route.fullPath) {
    const label = returnLabels.get(router.resolve(previousPath).name);
    if (label) return { to: previousPath, label, fromHistory: true };
  }
  return { to: { name: "home" }, label: "В каталог", fromHistory: false };
});
function returnToList(event, navigate) {
  if (!returnLink.value.fromHistory) return navigate(event);
  if (event.defaultPrevented || event.button !== 0 || event.metaKey ||
      event.ctrlKey || event.shiftKey || event.altKey) return;

  event.preventDefault();
  router.back();
}
const specs = computed(() =>
  [
    ["Категория", product.value?.category],
    ["Подкатегория", productSubcategories(product.value).join(" / ")],
  ].filter((item) => item[1]),
);
async function load() {
  const current = ++request;
  loading.value = true;
  error.value = "";
  added.value = false;
  try {
    const { data } = await productsApi.getById(route.params.id);
    if (current === request) product.value = data;
  } catch (err) {
    if (current === request)
      error.value =
        err.response?.status === 404
          ? "Товар не найден"
          : "Не удалось загрузить товар";
  } finally {
    if (current === request) loading.value = false;
  }
}
function add() {
  cart.addToCart(product.value);
  added.value = true;
}
watch(() => route.params.id, load, { immediate: true });
</script>
<style scoped>
.product-detail-page {
  display: grid;
  min-width: 0;
  gap: 24px;
}
.detail-purchase {
  display: grid;
  justify-items: center;
  text-align: center;
}
.detail-add-button.is-added,
.detail-add-button.is-added:hover {
  background: var(--mint);
  color: var(--ink);
}
.detail-description-panel h2 {
  margin: 0 0 14px;
  font-size: 22px;
}
@media (max-width: 760px) {
  .detail-description-panel {
    padding: 22px;
  }
}
</style>
