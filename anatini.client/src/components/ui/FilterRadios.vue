<script setup lang="ts">
  import type { Filters } from '@/common/filters';
  import RadioFieldset from '@/components/ui/RadioFieldset.vue';

  const model = defineModel<Filters>({ required: true });

  defineProps<{
    contentType: string,
  }>();
</script>

<template>
  <details>
    <summary>Liked {{contentType}}s</summary>

    <RadioFieldset
      v-model="model.liked"
      :radios="[
        { name: 'liked', value: 'all', id: 'likedAll', label: 'No filter' },
        { name: 'liked', value: 'only', id: 'likedOnly', label: 'Show only liked' },
        { name: 'liked', value: 'hide', id: 'likedHide', label: 'Hide liked' }
      ]"
      :legend="`Liked ${contentType} Options`" />
  </details>

  <details>
    <summary>Bookmarked {{contentType}}s</summary>

    <RadioFieldset
      v-model="model.bookmarked"
      :radios="[
        { name: 'bookmarked', value: 'all', id: 'bookmarkedAll', label: 'No filter' },
        { name: 'bookmarked', value: 'only', id: 'bookmarkedOnly', label: 'Show only bookmarked' },
        { name: 'bookmarked', value: 'hide', id: 'bookmarkedHide', label: 'Hide bookmarked' }
      ]"
      :legend="`Bookmarked ${contentType} Options`" />
  </details>

  <details>
    <summary>Hidden {{contentType}}s</summary>

    <RadioFieldset
      v-model="model.hidden"
      :radios="[
        { name: 'hidden', value: 'hide', id: 'hiddenHide', label: 'No filter' },
        { name: 'hidden', value: 'show', id: 'hiddenShow', label: 'Show hidden' },
        { name: 'hidden', value: 'only', id: 'hiddenOnly', label: 'Show only hidden' }
      ]"
      :legend="`Hidden ${contentType} Options`" />
  </details>

  <details>
    <summary>Followed Owners</summary>

    <RadioFieldset
      v-model="model.ownerFollowed"
      :radios="[
        { name: 'ownerFollowed', value: 'all', id: 'ownerFollowedAll', label: 'No filter' },
        { name: 'ownerFollowed', value: 'only', id: 'ownerFollowedOnly', label: 'Show only followed' },
        { name: 'ownerFollowed', value: 'hide', id: 'ownerFollowedHide', label: 'Hide followed' }
      ]"
      legend="Followed Owners Options" />
  </details>

    <details>
    <summary>Hidden Owners</summary>

    <RadioFieldset
      v-model="model.ownerHidden"
      :radios="[
        { name: 'ownerHidden', value: 'hide', id: 'ownerHiddenHide', label: 'No filter' },
        { name: 'ownerHidden', value: 'show', id: 'ownerHiddenShow', label: 'Show hidden' },
        { name: 'ownerHidden', value: 'only', id: 'ownerHiddenOnly', label: 'Show only hidden' }
      ]"
      legend="Hidden Owners Options" />
  </details>
</template>
