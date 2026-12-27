<template>
    <div class="container">

    </div>
</template>
<script setup>
import { ref, reactive, computed, onMounted } from 'vue';
import { useBookStore } from '@/stores/BookStore';



const loading = ref(false);
const error = ref(null);
const bookStore = useBookStore();

onMounted(async () => {
await bookStore.getAllBooks();
});
</script>
<style scoped>
.container {
    display: flex;
    width: 100%;
}
</style>