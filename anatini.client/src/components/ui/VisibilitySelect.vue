<script setup lang="ts">
  import { ref } from 'vue';
  import type { Visibility } from '@/common/types';
  import InputSelect from '@/components/ui/InputSelect.vue';

  const model = defineModel<Visibility>({ required: true });

  const props = defineProps<{
    publicDisabled?: boolean,
  }>();

  const visibilityOptions = ref([
    { text: 'Public', value: 'Public', disabled: props.publicDisabled ?? false },
    { text: 'Protected', value: 'Protected' }
  ]);
</script>

<template>
  <InputSelect
    v-model="model"
    label="Visibility Level"
    id="visibility"
    name="visibility"
    :options="visibilityOptions"
    help="Publicly visible, protected to only be visible to trusted users, or private to only be visible to privately trusted users, I need to reword this to explain it better" />
</template>
