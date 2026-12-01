<script setup lang="ts">
  import { ContentBody } from '@/common/utils';

  defineProps<{
    dataAbout: string | null,
  }>();
</script>

<template>
  <section id="panel-about" role="tabpanel" aria-labelledby="tab-about">
    <article>
      <ContentBody v-if="dataAbout !== null" :html="dataAbout" />
    </article>
  </section>
</template>
