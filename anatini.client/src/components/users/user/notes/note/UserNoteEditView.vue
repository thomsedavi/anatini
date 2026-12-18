<script setup lang="ts">
  import { ref, watch } from 'vue';
  import { useRoute, useRouter } from 'vue-router';
  import { apiFetchAuthenticated } from '@/common/apiFetch';
  import { formatDateTimeNz } from '@/common/dateUtils';
  import { markdownArticleToHtmlArticle } from '@/common/markdownToHtml/markdownArticleToHtmlArticle';
  import type { APIResponse, ContentStatus, InputError, Note, Status, StatusActions, Visibility } from '@/common/types';
  import { parseFromBodyString, parseParams, tidy, type Params } from '@/common/utils';
  import InputText from '@/components/ui/InputText.vue';
  import InputTextArea from '@/components/ui/InputTextArea.vue';
  import StatusSelect from '@/components/ui/StatusSelect.vue';
  import SubmitButton from '@/components/ui/SubmitButton.vue';
  import VisibilitySelect from '@/components/ui/VisibilitySelect.vue';

  const route = useRoute();
  const router = useRouter();

  const props = defineProps<{
    dataUserHandle: string,
    dataUserName: string,
    dataUserVisibility: Visibility,
    dataStatus: Status,
    dataInputErrors: InputError[],
  }>();

  const emit = defineEmits<{
    'update-status': [newStatus: Status],
    'update-errors': [newInputErrors: InputError[]],
  }>();

  const noteResponse = ref<APIResponse<Note>>({});
  const inputBody = ref<string>('');
  const inputVisibility = ref<Visibility>(props.dataUserVisibility);
  const inputStatus = ref<ContentStatus>('Published');
  const inputNotePublishedAtNz = ref<string>('');

  watch([() => route.params.userId, () => route.params.noteId], (params: Params) => fetchNote(parseParams(params)), { immediate: true });

  async function fetchNote(params: string[]) {
    const input = `users/${params[0]}/notes/${params[1]}`;

    const statusActions: StatusActions = {
      200: (response?: Response) => {
        response?.json()
          .then((value: Note) => {
            noteResponse.value = { data: value };
            inputBody.value = parseFromBodyString(`<article>${value.body}</article>`);
            inputVisibility.value = value.visibility;
            inputStatus.value = value.status;
            inputNotePublishedAtNz.value = formatDateTimeNz(value.publishedAtNz);
          })
          .catch(() => {
            noteResponse.value = { error: { status: 'unknown', heading: 'Unknown Error', body: 'There was a problem fetching your note, please reload the page' }};
          });
      },
      404: () => {
        noteResponse.value = { error: { status: '404', heading: '404 Not Found', body: 'Note not found' }};
      },
      500: () => {
        noteResponse.value = { error: { status: '500', heading: '500 Internal Server Error', body: 'There was a problem fetching your note, please reload the page' }};
      },
    };

    apiFetchAuthenticated({ input, statusActions });
  };

  function noChange(): boolean {
    if (noteResponse.value.data === undefined) {
      return true;
    } else if (tidy(inputBody.value) !== '' && markdownArticleToHtmlArticle(inputBody.value) !== noteResponse.value.data.body) {
      return false;
    } else if (inputVisibility.value !== noteResponse.value.data.visibility) {
      return false;
    } else if (inputStatus.value !== noteResponse.value.data.status) {
      return false;
    } else if (inputNotePublishedAtNz.value !== '' && inputNotePublishedAtNz.value !== formatDateTimeNz(noteResponse.value.data.publishedAtNz)) {
      return false;
    }

    return true;
  }

  function getError(id: string): string | undefined {
    return props.dataInputErrors.find(inputError => inputError.id === id)?.message;
  }

  async function patchNote() {
    if (noteResponse.value.data === undefined) {
      return;
    }

    emit('update-errors', []);

    if (noChange()) {
      emit('update-errors', [{ id: 'article', message: 'Note has not been modified' }]);

      return;
    }
    
    if (tidy(inputBody.value) === '') {
      emit('update-errors', [{ id: 'body', message: 'Content is required' }]);

      return;
    }

    emit('update-status', 'pending');

    const input = `users/${route.params.userId}/notes/${route.params.noteId}`;

    const statusActions: StatusActions = {
      204: () => {
        router.push({ name: 'UserNote', params: { userId: props.dataUserHandle, noteId: noteResponse.value.data!.handle } });
      }
    }

    const body = new FormData();

    if (markdownArticleToHtmlArticle(inputBody.value) !== noteResponse.value.data.body) {
      body.append('body', markdownArticleToHtmlArticle(inputBody.value));
    }

    if (inputVisibility.value !== noteResponse.value.data.visibility) {
      body.append('visibility', inputVisibility.value);
    }

    if (inputStatus.value !== noteResponse.value.data.status) {
      body.append('status', inputStatus.value);
    }

    if (inputNotePublishedAtNz.value !== '' && inputNotePublishedAtNz.value !== formatDateTimeNz(noteResponse.value.data.publishedAtNz)) {
      body.append('publishedAtNz', inputNotePublishedAtNz.value);
    }

    const init = { method: "PATCH", body: body };

    apiFetchAuthenticated({ input, statusActions, init });
  }
</script>

<template>
  <section id="panel-notes" role="tabpanel" aria-labelledby="tab-notes">
    <nav aria-label="Breadcrumb">
      <ol role="list">
        <li>
          <RouterLink :to="{ name: 'UserNotes', params: { userId: dataUserHandle } }"><span aria-hidden="true">&larr;</span> Back to all notes by {{ dataUserName }}</RouterLink>
        </li>
      </ol>
    </nav>

    <header>
      <h2>Edit Note</h2>
    </header>

    <template v-if="noteResponse === null">
      <p role="status" class="visually-hidden" aria-live="polite">Please wait while the note information is fetched.</p>
                
      <progress max="100">Fetching note...</progress>
    </template>

    <template v-if="noteResponse.error !== undefined">
      <p>
        {{ noteResponse.error.body }}
      </p>
    </template>

    <template v-if="noteResponse.data !== undefined">
      <form @submit.prevent="patchNote" :action="`/api/users/${route.params.userId}/notes/${route.params.noteId}`" method="POST" novalidate>
        <InputTextArea
          v-model="inputBody"
          type="Note"
          label="Content"
          name="body"
          id="body"
          :maxLength="512"
          :error="getError('body')" />

        <VisibilitySelect v-model="inputVisibility" :public-disabled="dataUserVisibility !== 'Public'" />

        <StatusSelect v-model="inputStatus" />

        <InputText
          v-model="inputNotePublishedAtNz"
          type="datetime-local"
          label="Date & Time (NZ)"
          name="publishedAtNz"
          id="publishedAtNz"
          help="Leave blank to publish immediately. Notes set in the future will not be visible until that scheduled time."
          :error="getError('publishedAtNz')" />

        <SubmitButton
          :busy="dataStatus === 'pending'"
          text="Update"
          busy-text="Updating..." />
      </form>
    </template>
  </section>
</template>
