<template>
  <div class="product-gallery">
    <ProductImage
      class="product-image--square gallery-main"
      :product="product"
      :src="images[selectedIndex]"
      :alt="imageAlt"
      loading="eager"
    />
    <div v-if="images.length > 1" class="gallery-thumbnails" role="group" aria-label="Фотографии товара">
      <button
        v-for="(image, index) in images"
        :key="image"
        type="button"
        class="gallery-thumbnail"
        :aria-label="'Фото ' + (index + 1) + ' из ' + images.length"
        :aria-pressed="index === selectedIndex"
        @click="selectedIndex = index"
      >
        <ProductImage
          class="product-image--square"
          :product="product"
          :src="image"
          alt=""
          aria-hidden="true"
        />
      </button>
    </div>
  </div>
</template>

<script setup>
import { computed, ref } from "vue";
import { productImages } from "@/utils/products";
import ProductImage from "./ProductImage.vue";

const props = defineProps({ product: { type: Object, required: true } });
const images = computed(() => productImages(props.product));
const selectedIndex = ref(0);
const imageAlt = computed(() => {
  const title = props.product.title || "Товар";
  return images.value.length > 1
    ? title + " — фото " + (selectedIndex.value + 1) + " из " + images.value.length
    : title;
});
</script>

<style scoped>
.product-gallery {
  min-width: 0;
  max-width: 520px;
  align-self: start;
}
.gallery-main {
  border: 1px solid var(--border);
}
.gallery-thumbnails {
  display: flex;
  gap: 8px;
  overflow-x: auto;
  padding: 5px 5px 8px;
  margin: 9px -5px 0;
}
.gallery-thumbnail {
  flex: 0 0 62px;
  padding: 3px;
  border: 1px solid var(--border);
  border-radius: 10px;
  background: #fff;
}
.gallery-thumbnail:hover,
.gallery-thumbnail[aria-pressed="true"] {
  border-color: var(--purple);
}
.gallery-thumbnail[aria-pressed="true"] {
  box-shadow: inset 0 0 0 1px var(--purple);
}
.gallery-thumbnail:focus-visible {
  outline-offset: 1px;
}
.gallery-thumbnail :deep(.product-image) {
  border-radius: 6px;
}
.gallery-thumbnail :deep(.image-placeholder span) {
  display: none;
}
.gallery-thumbnail :deep(.image-placeholder .icon) {
  width: 20px;
  height: 20px;
}
</style>
