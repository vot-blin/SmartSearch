<template>
  <div ref="root" class="filter-select" @focusout="onBlur" @keydown.esc.prevent.stop="close">
    <button
      ref="trigger"
      type="button"
      class="input-base filter-trigger"
      :aria-label="label"
      aria-haspopup="listbox"
      :aria-expanded="open"
      :aria-controls="id"
      @click="toggle"
      @keydown.down.prevent="show"
      @keydown.up.prevent="show"
    >
      <span>{{ selectedOption?.label ?? emptyLabel }}</span>
      <span aria-hidden="true">⌄</span>
    </button>
    <div v-if="open" :id="id" class="filter-options" role="listbox" :aria-label="label" @keydown="navigate">
      <button
        v-for="(option, index) in choices"
        :key="option.value"
        type="button"
        role="option"
        :aria-selected="option.value === modelValue"
        :tabindex="index === active ? 0 : -1"
        @focus="active = index"
        @click="choose(option.value)"
      >
        {{ option.label }}
      </button>
    </div>
  </div>
</template>
<script setup>
import { computed, ref, nextTick, useId, onMounted, onBeforeUnmount } from "vue";
const props = defineProps({
  modelValue: { type: [String, Number], default: "" },
  options: { type: Array, required: true },
  label: { type: String, required: true },
  emptyLabel: { type: String, required: true },
});
const emit = defineEmits(["update:modelValue"]);
const root = ref(null);
const trigger = ref(null);
const open = ref(false);
const active = ref(0);
const id = `filter-options-${useId()}`;
const choices = computed(() => [{ value: "", label: props.emptyLabel }, ...props.options]);
const selectedOption = computed(() => choices.value.find(option => option.value === props.modelValue));
async function focusOption() {
  await nextTick();
  root.value?.querySelectorAll('[role="option"]')[active.value]?.focus();
}
function show() {
  open.value = true;
  active.value = Math.max(0, choices.value.indexOf(selectedOption.value));
  focusOption();
}
function toggle() {
  if (open.value) close();
  else show();
}
function close() {
  open.value = false;
  trigger.value?.focus();
}
function choose(value) {
  emit("update:modelValue", value);
  close();
}
function onBlur(event) {
  if (!root.value?.contains(event.relatedTarget)) open.value = false;
}
function outside(event) {
  if (!root.value?.contains(event.target)) open.value = false;
}
function navigate(event) {
  if (!["ArrowDown", "ArrowUp", "Home", "End"].includes(event.key)) return;
  event.preventDefault();

  const count = choices.value.length;
  if (event.key === "Home") active.value = 0;
  else if (event.key === "End") active.value = count - 1;
  else {
    const step = event.key === "ArrowDown" ? 1 : -1;
    active.value = (active.value + step + count) % count;
  }
  focusOption();
}
onMounted(() => document.addEventListener("pointerdown", outside));
onBeforeUnmount(() => document.removeEventListener("pointerdown", outside));
</script>
<style scoped>
.filter-select {
  position: relative;
  min-width: 0;
}
.filter-trigger {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 10px;
  text-align: left;
  font-weight: 600;
}
.filter-trigger span:first-child {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}
.filter-options {
  position: absolute;
  left: 0;
  right: 0;
  top: calc(100% + 8px);
  z-index: 35;
  padding: 6px;
  max-height: 280px;
  overflow-y: auto;
  background: rgba(248, 247, 252, 0.82);
  backdrop-filter: blur(18px);
  -webkit-backdrop-filter: blur(18px);
  border: 1px solid var(--border);
  border-radius: 12px;
  box-shadow: 0 12px 32px #211c2f18;
}
.filter-options button {
  display: block;
  width: 100%;
  border: 0;
  padding: 10px 12px;
  border-radius: 8px;
  text-align: left;
  background: transparent;
  color: var(--ink);
  font-size: 13px;
}
.filter-options button:hover,
.filter-options button:focus-visible,
.filter-options button[aria-selected="true"] {
  background: var(--soft);
  color: var(--purple);
  outline-offset: -3px;
}
</style>
