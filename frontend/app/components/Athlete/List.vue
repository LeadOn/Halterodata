<script setup lang="ts">
import type {AthleteDto} from "~/lib/types/AthleteDto";
import {PLACEHOLDER} from "~/lib/utils/format";

/** Athlètes en lignes cliquables : nom, licence, année de naissance, club. */
defineProps<{athletes: AthleteDto[]}>();
</script>

<template>
  <ul
    class="border-line bg-line grid gap-px overflow-hidden rounded-xl border md:grid-cols-2">
    <li
      v-for="athlete in athletes"
      :key="athlete.id"
      class="md:odd:last:col-span-2">
      <NuxtLink
        :to="`/athlete/${athlete.id}`"
        class="group bg-surface hover:bg-sunken flex h-full items-center gap-4 px-5 py-3.5 transition-colors duration-150">
        <span class="min-w-0 flex-1">
          <span
            class="text-fg-strong group-hover:text-link block font-semibold transition-colors duration-150">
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
      </NuxtLink>
    </li>
  </ul>
</template>
