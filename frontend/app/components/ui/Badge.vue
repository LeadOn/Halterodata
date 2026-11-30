<script setup lang="ts">
import type {BadgeVariant} from "~/lib/types/Badge";

const props = withDefaults(defineProps<{variant?: BadgeVariant}>(), {
  variant: "neutral",
});

const VARIANT_CLASSES: Record<BadgeVariant, string> = {
  neutral: "bg-sunken text-fg-strong",
  primary: "bg-primary text-on-primary",
};

const variantClass = computed(() => VARIANT_CLASSES[props.variant]);
</script>

<template>
  <span
    :class="[
      'font-condensed inline-flex items-center rounded-full px-2.5 py-0.5 text-[0.8125rem] font-semibold tracking-wide whitespace-nowrap uppercase',
      variantClass,
    ]">
    <slot />
  </span>
</template>
