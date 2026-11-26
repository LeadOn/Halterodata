<script setup lang="ts">
const props = withDefaults(
  defineProps<{
    /** Libellé lu par les lecteurs d'écran et affiché en indication. */
    label?: string;
    submitLabel?: string;
    clearLabel?: string;
  }>(),
  {
    label: "Rechercher",
    submitLabel: "Rechercher",
    clearLabel: "Effacer la recherche",
  },
);

const emit = defineEmits<{submit: []; clear: []}>();

/** Terme saisi, lié en `v-model` par la page. */
const term = defineModel<string>({required: true});

const hasTerm = computed(() => term.value.length > 0);
const inputId = useId();
const placeholder = computed(() => `${props.label}…`);
</script>

<template>
  <form
    role="search"
    class="flex flex-col gap-3 sm:flex-row sm:items-center"
    @submit.prevent="emit('submit')">
    <div
      class="border-line-strong bg-surface focus-within:border-link flex flex-1 items-center gap-2 rounded-full border p-1.5 transition-colors duration-150">
      <label :for="inputId" class="sr-only">{{ label }}</label>
      <UiIcon name="search" size="md" class="text-fg-muted ml-3" />
      <input
        :id="inputId"
        v-model="term"
        type="search"
        :placeholder="placeholder"
        autocomplete="off"
        class="text-fg placeholder:text-fg-muted h-11 min-w-0 flex-1 bg-transparent text-base focus-visible:outline-none [&::-webkit-search-cancel-button]:appearance-none" />
      <button
        v-if="hasTerm"
        type="button"
        :aria-label="clearLabel"
        class="text-fg-muted hover:bg-sunken hover:text-fg flex size-9 shrink-0 cursor-pointer items-center justify-center rounded-full transition-colors duration-150"
        @click="emit('clear')">
        <UiIcon name="x" />
      </button>
      <UiButton type="submit">{{ submitLabel }}</UiButton>
    </div>
    <slot name="filters" />
  </form>
</template>
