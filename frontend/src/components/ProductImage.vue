<template>
  <div class="product-image">
    <img
      v-if="imageSrc && !failed"
      :key="imageSrc"
      :src="imageSrc"
      :alt="alt ?? (product.title || 'Товар')"
      :loading="loading"
      @error="failed = true"
    />
    <div v-else class="image-placeholder">
      <AppIcon name="image" /><span>Фото пока нет</span>
    </div>
  </div>
</template>
<script setup>
import { computed, ref, watch } from "vue";
import AppIcon from "./AppIcon.vue";
import { productImage } from "@/utils/products";
const props = defineProps({
  product: { type: Object, required: true },
  src: String,
  alt: String,
  loading: { type: String, default: "lazy" },
});
const imageSrc = computed(() => props.src ?? productImage(props.product));
const failed = ref(false);
watch(imageSrc, () => {
  failed.value = false;
});
</script>
