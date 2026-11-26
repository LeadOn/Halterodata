<script setup lang="ts">
/**
 * Bouton du design system, en pilule. Rendu en lien (`NuxtLink`) quand `to`
 * est fourni, en `<button>` sinon. Un seul bouton `primary` par zone d'action.
 */
const props = withDefaults(
  defineProps<{
    variant?: "primary" | "secondary" | "ghost";
    size?: "sm" | "md";
    to?: string;
    type?: "button" | "submit";
    disabled?: boolean;
  }>(),
  {
    variant: "primary",
    size: "md",
    to: undefined,
    type: "button",
    disabled: false,
  },
);

const VARIANT_CLASSES = {
  primary: "bg-primary text-on-primary hover:bg-primary/90",
  secondary:
    "border-fg-strong text-fg-strong hover:bg-fg-strong hover:text-canvas border-[1.5px]",
  ghost: "text-fg-strong hover:bg-sunken",
} as const;

const SIZE_CLASSES = {
  sm: "h-10 px-4 text-sm",
  md: "h-11 px-5 text-[0.9375rem]",
} as const;

const classes = computed(() => [
  "inline-flex cursor-pointer items-center justify-center gap-2 rounded-full font-semibold whitespace-nowrap transition-colors duration-150 disabled:cursor-not-allowed disabled:opacity-50",
  VARIANT_CLASSES[props.variant],
  SIZE_CLASSES[props.size],
]);
</script>

<template>
  <NuxtLink v-if="to" :to="to" :class="classes">
    <slot />
  </NuxtLink>
  <button v-else :type="type" :disabled="disabled" :class="classes">
    <slot />
  </button>
</template>
