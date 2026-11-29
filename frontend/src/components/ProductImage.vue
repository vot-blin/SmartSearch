<template>
  <div class="product-image">
    <img
      v-if="src && !failed"
      :src="src"
      :alt="product.title || 'Товар'"
      loading="lazy"
      decoding="async"
      referrerpolicy="no-referrer"
      @error="useNextImage"
    />
    <div v-else class="image-placeholder">
      <AppIcon name="image" /><span>Фото пока нет</span>
    </div>
  </div>
</template>
<script setup>
import { computed, ref, watch } from "vue";
import AppIcon from "./AppIcon.vue";
import { productImages } from "@/utils/products";
const props = defineProps({ product: { type: Object, required: true } });
const images = computed(() => productImages(props.product));
const imageIndex = ref(0);
const failed = ref(false);
const src = computed(() => images.value[imageIndex.value] || "");
function useNextImage() {
  if (imageIndex.value < images.value.length - 1) {
    imageIndex.value += 1;
    return;
  }
  failed.value = true;
}
watch(images, () => {
  imageIndex.value = 0;
  failed.value = false;
});
</script>
