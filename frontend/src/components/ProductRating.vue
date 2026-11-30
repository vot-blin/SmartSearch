<template>
  <span v-if="label" class="product-rating" role="img" :aria-label="label">
    <span class="rating-stars" aria-hidden="true">
      ★★★★★
      <span class="rating-stars-fill" :style="{ width: fillWidth }">★★★★★</span>
    </span>
    <span class="rating-value">{{ score }}</span>
    <span v-if="countLabel" class="rating-count">({{ countLabel }})</span>
  </span>
</template>

<script setup>
import { computed } from "vue";

const props = defineProps({
  rating: Number,
  count: Number,
});

const score = computed(() =>
  Number.isFinite(props.rating) && props.rating > 0 && props.rating <= 5
    ? props.rating.toFixed(1).replace(".", ",")
    : "",
);
const countLabel = computed(() =>
  Number.isInteger(props.count) && props.count > 0
    ? props.count.toLocaleString("ru-RU")
    : "",
);
const fillWidth = computed(() => (props.rating / 5) * 100 + "%");
const label = computed(() => {
  if (!score.value) return "";
  const rating = "Рейтинг " + score.value + " из 5";
  return countLabel.value ? rating + ". Число оценок " + countLabel.value : rating;
});
</script>

<style scoped>
.product-rating {
  display: inline-flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 3px 6px;
  font-size: 12px;
  line-height: 1.25;
}
.rating-stars {
  position: relative;
  color: var(--border);
  font: 14px/1 "Segoe UI Symbol", Arial, sans-serif;
  white-space: nowrap;
}
.rating-stars-fill {
  position: absolute;
  inset: 0 auto 0 0;
  overflow: hidden;
  color: var(--mint);
}
.rating-value {
  font-weight: 800;
}
.rating-count {
  color: var(--muted);
}
</style>
