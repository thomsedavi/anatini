<script setup lang="ts">
  import { ref } from 'vue';
  import type { ContentStatus } from '@/common/types';
  import InputSelect from '@/components/ui/InputSelect.vue';

  const model = defineModel<ContentStatus>({ required: true });

  const props = defineProps<{
    archiveActive?: boolean,
  }>();

  const statusOptions = ref([
    { text: 'Draft', value: 'Draft' },
    { text: 'Published', value: 'Published' },
    { text: 'Archived', value: 'Archived', active: props.archiveActive ?? true }
  ]);
</script>

<template>
  <InputSelect
    v-model="model"
    label="Status"
    id="Status"
    name="Status"
    :options="statusOptions"
    help="Draft or Published" />
</template>
