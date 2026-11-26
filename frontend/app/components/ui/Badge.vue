<script setup lang="ts">
import type {BadgeVariant} from "~/lib/types/Badge";

const props = withDefaults(
  defineProps<{
    variant?: BadgeVariant;
    /** Pastille animée, pour un état « en direct ». */
    dot?: boolean;
  }>(),
  {variant: "neutral", dot: false},
);

const VARIANT_CLASSES: Record<BadgeVariant, string> = {
  neutral:
    "bg-sunken text-fg-strong font-condensed font-semibold uppercase tracking-wide text-[0.8125rem]",
  outline: "border-line-strong text-fg-muted border text-xs font-medium",
  primary:
    "bg-primary text-on-primary font-condensed font-semibold uppercase tracking-wide text-[0.8125rem]",
};

const variantClass = computed(() => VARIANT_CLASSES[props.variant]);
</script>

<template>
  <span
    :class="[
      'inline-flex items-center gap-1.5 rounded-full px-3 py-1 whitespace-nowrap',
      variantClass,
    ]">
    <span
      v-if="dot"
      class="size-1.5 animate-pulse rounded-full bg-current"
      aria-hidden="true" />
    <slot />
  </span>
</template>
