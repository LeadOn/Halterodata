<template>
  <div class="bg-sunken flex h-96 items-end rounded-3xl p-4">
    <div class="bg-surface w-full rounded-2xl p-5">
      <UiSkeleton class="h-3 w-40" />
      <UiSkeleton class="mt-3 h-6 w-2/3" />
      <div class="mt-4 flex gap-5">
        <UiSkeleton v-for="i in 3" :key="i" class="h-12 w-16" />
      </div>
    </div>
  </div>
</template>
