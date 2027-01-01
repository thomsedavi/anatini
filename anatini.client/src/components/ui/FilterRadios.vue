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
    <summary>Followed Profiles</summary>

    <RadioFieldset
      v-model="model.profileFollowed"
      :radios="[
        { name: 'profileFollowed', value: 'all', id: 'profileFollowedAll', label: 'No filter' },
        { name: 'profileFollowed', value: 'only', id: 'profileFollowedOnly', label: 'Show only followed' },
        { name: 'profileFollowed', value: 'hide', id: 'profileFollowedHide', label: 'Hide followed' }
      ]"
      legend="Followed Profiles Options" />
  </details>

    <details>
    <summary>Hidden Profiles</summary>

    <RadioFieldset
      v-model="model.profileHidden"
      :radios="[
        { name: 'profileHidden', value: 'hide', id: 'profileHiddenHide', label: 'No filter' },
        { name: 'profileHidden', value: 'show', id: 'profileHiddenShow', label: 'Show hidden' },
        { name: 'profileHidden', value: 'only', id: 'profileHiddenOnly', label: 'Show only hidden' }
      ]"
      legend="Hidden Profiles Options" />
  </details>
</template>
