<script setup lang="ts">
import type {AthleteDto} from "~/lib/types/AthleteDto";
import {PLACEHOLDER} from "~/lib/utils/format";

/** Athlètes en lignes cliquables : nom, licence, année de naissance, club. */
defineProps<{athletes: AthleteDto[]}>();
</script>

<template>
  <ul class="grid gap-2 md:grid-cols-2">
    <li v-for="athlete in athletes" :key="athlete.id">
      <NuxtLink
        :to="`/athlete/${athlete.id}`"
        class="border-line bg-surface hover:border-line-strong flex items-center gap-4 rounded-2xl border px-5 py-4 transition-colors duration-150">
        <span class="min-w-0 flex-1">
          <span class="text-fg-strong block font-bold">
            {{ athlete.fullName ?? PLACEHOLDER }}
          </span>
          <span class="text-fg-muted block text-sm tabular-nums">
            Licence {{ athlete.licenceId }}
            <template v-if="athlete.birthYear">
              · {{ athlete.birthYear }}</template
            >
            <template v-if="athlete.currentClub">
              · {{ athlete.currentClub }}</template
            >
          </span>
        </span>
        <UiIcon name="chevron-right" class="text-fg-muted shrink-0" />
      </NuxtLink>
    </li>
  </ul>
</template>
