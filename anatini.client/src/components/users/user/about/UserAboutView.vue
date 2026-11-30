<script setup lang="ts">
  import { ContentBody } from '@/common/utils';

  defineProps<{
    dataAbout: string,
  }>();
</script>

<template>
  <section id="panel-about" role="tabpanel" aria-labelledby="tab-about">
    <article>
      <ContentBody :html="dataAbout" />
    </article>
  </section>
</template>
