<script setup lang="ts">
  import { nextTick, ref } from 'vue';
  import { markdownArticleToHtmlArticle } from '@/common/markdownToHtml/markdownArticleToHtmlArticle';
  import { getTabIndex, tidy } from '@/common/utils';

  const model = defineModel<string>({ required: true });

  defineProps<{
    label: string,
    type: string,
    name: string,
    id: string,
    error?: string,
    maxLength?: number,
    help?: string,
  }>();

  const tabIndex = ref<number>(0);
  const tabRefs = ref<HTMLButtonElement[]>([]);

  function handleKeyDown(event: KeyboardEvent, index: number): void {
    if (event.key === 'Tab') {
      return;
    }

    event.preventDefault();

    const newIndex = getTabIndex(event.key, index, 2);

    if (newIndex !== undefined) {
      tabIndex.value = newIndex;

      nextTick(() => {
        tabRefs.value[newIndex]?.focus();
      });
    }
  }

  function handleClickTab(index: number): void {
    tabIndex.value = index;

    nextTick(() => {
      tabRefs.value[index]?.focus();
    });
  }
</script>

<template>
  <fieldset>
    <legend class="visually-hidden">{{ label }}</legend>

    <ul role="tablist">
      <li role="presentation">
        <button
          id="tab-write"
          role="tab"
          :aria-selected="tabIndex === 0"
          aria-controls="panel-write"
          :tabindex="tabIndex === 0 ? undefined : -1"
          type="button"
          @click="() => handleClickTab(0)"
          @keydown="(event: KeyboardEvent) => handleKeyDown(event, 0)"
          :ref="(ref) => tabRefs.push(ref as HTMLButtonElement)">
          Write
        </button>
      </li>
      <li role="presentation">
        <button
          id="tab-preview"
          role="tab"
          :aria-selected="tabIndex === 1"
          aria-controls="panel-preview"
          :tabindex="tabIndex === 1 ? undefined : -1"
          type="button"
          @click="() => handleClickTab(1)"
          @keydown="(event: KeyboardEvent) => handleKeyDown(event, 1)"
          :ref="(ref) => tabRefs.push(ref as HTMLButtonElement)">
          Preview
        </button>
      </li>
    </ul>

    <section
      id="panel-write"
      role="tabpanel"
      aria-labelledby="tab-write"
      :hidden="tabIndex !== 0">
      <label :for="`input-${id}`" class="visually-hidden">{{ label }} Input</label>
      <textarea
        :id="`input-${id}`"
        v-model="model"
        :name="name"
        :maxlength="maxLength ?? undefined"
        :aria-describedby="help ? `help-${id}` : undefined"
        :aria-invalid="error ? true : undefined"
        :aria-errormessage="error ? `error-${id}` : undefined"
        :placeholder="`Enter your ${type} ${label.toLowerCase()}. Supports *emphasis* and **strong** text.`"></textarea>
    </section>

    <section
      id="panel-preview"
      role="tabpanel"
      aria-labelledby="tab-preview"
      :hidden="tabIndex !== 1">
      <article v-html="tidy(model ?? '') !== '' ? markdownArticleToHtmlArticle(model ?? '') : '<p><em>Preview goes here</em></p>'"></article>
    </section>

    <small v-if="help" :id="`help-${id}`" :hidden="tabIndex !== 0">{{ help }}</small>

    <small v-if="error" :id="`error-${id}`" role="alert">{{ error }}</small>
  </fieldset>
</template>
