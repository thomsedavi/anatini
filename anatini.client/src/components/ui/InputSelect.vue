<script setup lang="ts">
  import type { SelectOption } from '@/common/types';

  const model = defineModel<string>({ required: true });

  defineProps<{
    label: string,
    name: string,
    options: SelectOption[],
    id: string,
    error?: string,
    help?: string,
    disabled?: boolean,
    hidden?: boolean,
  }>();
</script>

<template>
  <label :for="`input-${id}`" :hidden="hidden ?? undefined">{{ label }}</label>
  <select
    v-model="model"
    :name="name"
    :id="`input-${id}`"
    :disabled="disabled ?? undefined"
    :aria-invalid="error ? true : undefined"
    :aria-errormessage="error ? `error-${id}` : undefined"
    :hidden="hidden ?? undefined"
    :aria-describedby="help ? `help-${id}` : undefined">
    <option v-for="option in options.filter(option => option.active ?? true)" :value="option.value" :key="`${id}-${option.value}`" :disabled="option.disabled ?? undefined">
      {{ option.text }}
    </option>
  </select>
  <small v-if="help" :id="`help-${id}`" :hidden="hidden ?? undefined">{{ help }}</small>
  <small v-if="error" :id="`error-${id}`" role="alert" :hidden="hidden ?? undefined">{{ error }}</small>
</template>
